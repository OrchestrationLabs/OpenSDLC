"""Generate documentation PNGs with Graphviz and PyMuPDF.

Run python scripts/render_diagrams.py from any directory. This converts the
specific Mermaid subset in docs/assets/diagrams. Inspect changed output before
committing. Extend the parser for new Mermaid constructs.
"""
import json
import re
import subprocess
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1] / "docs/assets/diagrams"
quote = json.dumps


def sequence(lines, target):
    import fitz

    actors, messages = {}, []
    for line in lines:
        if line.startswith(("actor ", "participant ")):
            key, _, name = line.split(" ", 1)[1].partition(" as ")
            actors[key] = name or key
        else:
            a, arrow, b, label = re.fullmatch(r'(\w+)(--?>>)(\w+): (.+)', line).groups()
            messages.append((a, arrow, b, label))
    doc = fitz.open()
    height = 100 + 59 * len(messages)
    page = doc.new_page(width=800, height=height)
    navy, blue, teal = (.07,.15,.28), (.17,.34,.64), (.01,.40,.39)
    page.draw_rect(page.rect, fill=(.97,.98,1), color=None)
    def label(x,y,s,size=14,color=navy):
        width = fitz.get_text_length(s,fontsize=size)
        assert 0 < x-width/2 and x+width/2 < 800
        page.insert_text((x-width/2,y), s, fontsize=size,color=color)
    xs = dict(zip(actors,[75,290,510,725],strict=True))
    for k,x in xs.items():
        page.draw_rect((x-61,18,x+61,53),color=navy,fill=navy)
        label(x,41,actors[k],16,(1,1,1))
        page.draw_line((x,53),(x,height-25),color=(.73,.80,.89),dashes='[4 4] 0')
    for i,(a,arrow,b,s) in enumerate(messages):
        x,z,y=xs[a],xs[b],99+59*i
        color=teal if arrow=='-->>' else blue
        label((x+z)/2 if x!=z else x+41,y-10,s)
        if x==z:
            page.draw_polyline([(x,y),(x+78,y),(x+78,y+18),(x,y+18)],color=color,width=1.6)
            y+=18
        else:
            page.draw_line((x,y),(z,y),color=color,width=1.6,dashes='[5 3] 0' if arrow=='-->>' else None)
        t=z+(9 if x>=z else -9)
        page.draw_polyline([(z,y),(t,y-4),(t,y+4),(z,y)],color=color,fill=color)
    page.get_pixmap(matrix=fitz.Matrix(2,2)).save(str(target))


def graph(kind, lines, target):
    dot = ['digraph G {',
           'graph [bgcolor="#F8FAFC",pad=0.25,ranksep=0.32,nodesep=0.27,dpi=160]',
           'node [shape=box,style="filled,rounded",fontname="DejaVu Sans",fontsize=13,margin="0.20,0.12",color="#4577BD",fillcolor="#E6F0FF",fontcolor="#102645"]',
           'edge [fontname="DejaVu Sans",fontsize=11,color="#486483",fontcolor="#25486C",arrowsize=0.72]']
    seen=set()
    def node(token):
        key,shape=re.fullmatch(r'(\w+)(.*)',token).groups()
        if shape:
            name=shape.strip('[]{}()"')
            attrs=''
            if shape.startswith('{'):
                attrs='shape=hexagon fillcolor="#CBF5E9" color="#168276"'
            elif shape.startswith('[('):
                attrs='shape=cylinder'
            dot.append(f'{key} [label={quote(name)} {attrs}]')
        return key
    for line in lines:
        if kind=='erDiagram':
            a,rel,b,_,label=line.split()
            if rel=='}o--||':
                a,b,rel=b,a,'||--o{'
            head={'||--o{':'crowodot','||--|{':'crowtee'}[rel]
            for k in (a,b):
                if k not in seen:
                    dot.append(f'{k} [label={quote(k.replace("_"," ").capitalize())}]')
                    seen.add(k)
            dot.append(f'{a} -> {b} [dir=both arrowtail=teetee arrowhead={head} label={quote("   "+label+"   " if label else "")}]')
        elif line.startswith('subgraph '):
            dot.append('subgraph cluster_app { labelloc=b labeljust=c label='+quote(line.split('[')[1][:-1])+' fontname="DejaVu Sans" color="#9FB6D6" margin=18')
        elif line=='end':
            dot.append('}')
        elif ' -. ' in line:
            a,s=line.split(' -. ')
            label,b=s.split(' .-> ')
            dot.append(f'{node(a)} -> {node(b)} [label={quote("   "+label+"   " if label else "")} style=dashed]')
        else:
            a,b=line.split(' -->')
            label=''
            if b.startswith('|'):
                _,label,b=b.split('|')
            dot.append(f'{node(a)} -> {node(b.strip())} [label={quote("   "+label+"   " if label else "")}]')
    dot.append('}')
    subprocess.run(['dot','-Tpng','-o',str(target)],input='\n'.join(dot),text=True,check=True)


if __name__ == '__main__':
    for source in sorted(ROOT.glob('*.mmd')):
        kind,*lines=[s.strip() for s in source.read_text(encoding='utf8').splitlines() if s.strip()]
        target=source.with_suffix('.png')
        if kind=='sequenceDiagram':
            sequence(lines,target)
        else:
            graph(kind,lines,target)
