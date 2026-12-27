import path from 'node:path';

const FEATURES_DIRECTORY = 'features';
const SHARED_DIRECTORY = 'shared';
const PUBLIC_DIRECTORY = 'api';

/**
 * Finds the feature that owns a file and the source root that holds `features/`.
 * @param {string} filename
 * @returns {{ root: string, feature: string } | undefined}
 */
function locateFeature(filename) {
  const segments = filename.split(path.sep);
  const index = segments.lastIndexOf(FEATURES_DIRECTORY);
  const feature = segments[index + 1];
  if (index < 0 || feature === undefined || segments.length < index + 3) {
    return undefined;
  }
  return { root: segments.slice(0, index).join(path.sep), feature };
}

/**
 * @param {string[]} target Path segments of the import, relative to the source root.
 * @param {string} feature
 */
function isAllowed(target, feature) {
  const [top, owner, area] = target;
  if (top === SHARED_DIRECTORY) {
    return true;
  }
  return top === FEATURES_DIRECTORY && (owner === feature || area === PUBLIC_DIRECTORY);
}

/**
 * @param {import('eslint').Rule.RuleContext} context
 * @param {{ root: string, feature: string }} location
 * @param {import('estree').Node | null | undefined} source
 */
function checkSource(context, location, source) {
  const specifier = source?.type === 'Literal' ? source.value : undefined;
  if (!source || typeof specifier !== 'string' || !specifier.startsWith('.')) {
    return;
  }
  const resolved = path.resolve(path.dirname(context.filename), specifier);
  const target = path.relative(location.root, resolved).split(path.sep);
  if (!isAllowed(target, location.feature)) {
    const data = { feature: location.feature, specifier };
    context.report({ node: source, messageId: 'outside', data });
  }
}

/**
 * Limits a file under `features/<name>/` to relative imports from its own
 * feature, from `shared/` and from another feature's `api/`. Package imports
 * are not checked. Teach this rule any path alias before adding one.
 * @type {import('eslint').Rule.RuleModule}
 */
export default {
  meta: {
    type: 'problem',
    schema: [],
    messages: {
      outside:
        "Feature '{{feature}}' imports '{{specifier}}'. A feature imports only from shared/ and from another feature's api/.",
    },
  },
  create(context) {
    const location = locateFeature(context.filename);
    if (!location) {
      return {};
    }
    /** @param {{ source?: import('estree').Node | null }} node */
    const check = (node) => checkSource(context, location, node.source);
    return {
      ImportDeclaration: check,
      ExportNamedDeclaration: check,
      ExportAllDeclaration: check,
      ImportExpression: check,
    };
  },
};
