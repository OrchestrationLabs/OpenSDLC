import path from 'node:path';

const FEATURES_LAYER = 'features';
const SHARED_LAYER = 'shared';
const PUBLIC_FOLDER = 'api';

/**
 * @param {string} root
 * @param {string} file
 */
function segmentsBelow(root, file) {
  return path.relative(root, file).split(path.sep);
}

/**
 * Names the broken rule, or returns undefined when the import is allowed.
 * @param {string[]} from Path segments of the importing file, below the source root.
 * @param {string[]} to Path segments of the imported file, below the source root.
 * @returns {'feature' | 'shared' | undefined}
 */
function findViolation(from, to) {
  const [layer, feature] = from;
  const [targetLayer, owner, area] = to;
  if (layer === SHARED_LAYER) {
    return targetLayer === SHARED_LAYER ? undefined : 'shared';
  }
  if (layer !== FEATURES_LAYER || targetLayer === SHARED_LAYER) {
    return undefined;
  }
  const reachable = targetLayer === FEATURES_LAYER && (owner === feature || area === PUBLIC_FOLDER);
  return reachable ? undefined : 'feature';
}

/**
 * @param {import('eslint').Rule.RuleContext} context
 * @param {import('estree').Node | null | undefined} source
 */
function checkSource(context, source) {
  const specifier = source?.type === 'Literal' ? source.value : undefined;
  if (!source || typeof specifier !== 'string' || !specifier.startsWith('.')) {
    return;
  }
  const [{ root }] = /** @type {[{ root: string }]} */ (context.options);
  const from = segmentsBelow(root, context.filename);
  const to = segmentsBelow(root, path.resolve(path.dirname(context.filename), specifier));
  const messageId = findViolation(from, to);
  if (messageId) {
    context.report({ node: source, messageId, data: { specifier, feature: from[1] ?? '' } });
  }
}

/**
 * Keeps imports pointing one way below the source root given as `root`:
 *
 * - `shared/` imports only from `shared/`.
 * - `features/<name>/` imports only from its own feature, from `shared/` and
 *   from another feature's `api/`.
 * - `app/` is the composition root and imports anything. Neither layer above
 *   may import it.
 *
 * Only relative imports are resolved. Package imports are not checked. Teach
 * this rule any path alias before adding one.
 * @type {import('eslint').Rule.RuleModule}
 */
export default {
  meta: {
    type: 'problem',
    schema: [
      {
        type: 'object',
        properties: { root: { type: 'string' } },
        required: ['root'],
        additionalProperties: false,
      },
    ],
    messages: {
      feature:
        "Feature '{{feature}}' imports '{{specifier}}'. A feature imports only from its own folders, from shared/ and from another feature's api/.",
      shared: "shared/ imports '{{specifier}}'. shared/ imports only from shared/.",
    },
  },
  create(context) {
    /** @param {{ source?: import('estree').Node | null }} node */
    const check = (node) => {
      checkSource(context, node.source);
    };
    return {
      ImportDeclaration: check,
      ExportNamedDeclaration: check,
      ExportAllDeclaration: check,
      ImportExpression: check,
    };
  },
};
