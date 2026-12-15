"""Gera o PDF e o TXT de uma entrada do diário de bordo.

Uso:  python DiarioDeBordo/gerar_log.py DiarioDeBordo/entradas/AAAA-MM-DD_entrada-NN.json

Campos obrigatórios do JSON: numero, titulo, data, hora, tipo, secoes.
Opcionais: duracao, participantes, ausentes, registro, resumo.
Cada seção tem "titulo" e qualquer combinação de "texto", "itens",
"tabela" (com "cabecalho" opcional) e "imagens" (caminhos relativos a esta pasta).
"""
import json
import sys
import textwrap
from pathlib import Path
from xml.sax.saxutils import escape

from reportlab.lib.colors import HexColor, white
from reportlab.lib.pagesizes import A4
from reportlab.lib.styles import ParagraphStyle
from reportlab.lib.units import mm
from reportlab.lib.utils import ImageReader
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.platypus import (CondPageBreak, Image, Paragraph, SimpleDocTemplate,
                                Spacer, Table, TableStyle)

RAIZ = Path(__file__).resolve().parent

# Paleta padrão: púrpura + azul suave
PURPURA = HexColor("#4B2A7B")
PURPURA_MEDIO = HexColor("#7B5BB5")
AZUL = HexColor("#8FA8E0")
AZUL_CLARO = HexColor("#E8EEFB")
LILAS_CLARO = HexColor("#F3EFFA")
TEXTO = HexColor("#26222F")

LARGURA = A4[0] - 36 * mm


def registrar_fontes():
    pasta = Path("C:/Windows/Fonts")
    try:
        pdfmetrics.registerFont(TTFont("Corpo", str(pasta / "segoeui.ttf")))
        pdfmetrics.registerFont(TTFont("Negrito", str(pasta / "segoeuib.ttf")))
        return "Corpo", "Negrito"
    except Exception:
        return "Helvetica", "Helvetica-Bold"


FONTE, NEGRITO = registrar_fontes()


def estilo(nome, **kw):
    base = dict(fontName=FONTE, fontSize=10.5, leading=15, textColor=TEXTO)
    base.update(kw)
    return ParagraphStyle(nome, **base)


CORPO = estilo("corpo")
ITEM = estilo("item", leftIndent=14, bulletIndent=3, spaceAfter=3,
              bulletColor=PURPURA_MEDIO, bulletFontSize=12)
ROTULO = estilo("rotulo", fontName=NEGRITO, textColor=PURPURA)
CAB = estilo("cab", fontName=NEGRITO, textColor=white)
SECAO = estilo("secao", fontName=NEGRITO, fontSize=12.5, leading=17, textColor=PURPURA)


def p(texto, st=CORPO, **kw):
    return Paragraph(escape(str(texto)), st, **kw)


def faixa_secao(numero, titulo):
    t = Table([["", p(f"{numero}. {titulo}", SECAO)]], colWidths=[4, LARGURA - 4])
    t.setStyle(TableStyle([
        ("BACKGROUND", (0, 0), (0, 0), PURPURA),
        ("BACKGROUND", (1, 0), (1, 0), AZUL_CLARO),
        ("VALIGN", (0, 0), (-1, -1), "MIDDLE"),
        ("LEFTPADDING", (1, 0), (1, 0), 9),
        ("TOPPADDING", (0, 0), (-1, -1), 4),
        ("BOTTOMPADDING", (0, 0), (-1, -1), 5),
    ]))
    return t


def tabela(linhas, cabecalho=None):
    n = len(linhas[0])
    larguras = {2: [0.27, 0.73], 3: [0.19, 0.24, 0.57]}.get(n, [1 / n] * n)
    dados = [[p(c, ROTULO if i == 0 else CORPO) for i, c in enumerate(l)] for l in linhas]
    if cabecalho:
        dados.insert(0, [p(c, CAB) for c in cabecalho])
    t = Table(dados, colWidths=[LARGURA * f for f in larguras],
              repeatRows=1 if cabecalho else 0)
    inicio = 1 if cabecalho else 0
    regras = [
        ("VALIGN", (0, 0), (-1, -1), "TOP"),
        ("ROWBACKGROUNDS", (0, inicio), (-1, -1), [white, LILAS_CLARO]),
        ("LINEBELOW", (0, 0), (-1, -1), 0.5, AZUL),
        ("TOPPADDING", (0, 0), (-1, -1), 4),
        ("BOTTOMPADDING", (0, 0), (-1, -1), 6),
    ]
    if cabecalho:
        regras.append(("BACKGROUND", (0, 0), (-1, 0), PURPURA_MEDIO))
    t.setStyle(TableStyle(regras))
    return t


def ficha(e):
    campos = [("Data", f"{e['data']} às {e['hora']}"), ("Tipo", e["tipo"])]
    if e.get("duracao"):
        campos.append(("Duração", e["duracao"]))
    if e.get("participantes"):
        campos.append(("Participantes", ", ".join(e["participantes"])))
    if e.get("ausentes"):
        campos.append(("Ausentes", ", ".join(e["ausentes"])))
    if e.get("registro"):
        campos.append(("Registro", e["registro"]))
    return campos


def gerar_pdf(e, destino):
    def pagina(c, doc):
        w, h = A4
        c.saveState()
        if doc.page == 1:
            c.setFillColor(PURPURA)
            c.rect(0, h - 44 * mm, w, 44 * mm, stroke=0, fill=1)
            c.setFillColor(AZUL)
            c.rect(0, h - 46 * mm, w, 2 * mm, stroke=0, fill=1)
            c.setFont(NEGRITO, 10)
            c.drawString(18 * mm, h - 14 * mm, f"DIÁRIO DE BORDO  •  ENTRADA {e['numero']:02d}")
            titulo = Paragraph(escape(e["titulo"]),
                               estilo("t", fontName=NEGRITO, fontSize=19, leading=23, textColor=white))
            _, alt = titulo.wrap(LARGURA, 24 * mm)
            titulo.drawOn(c, 18 * mm, h - 20 * mm - alt)
        else:
            c.setFillColor(PURPURA)
            c.rect(0, h - 8 * mm, w, 8 * mm, stroke=0, fill=1)
            c.setFillColor(AZUL)
            c.rect(0, h - 9 * mm, w, 1 * mm, stroke=0, fill=1)
        c.setStrokeColor(AZUL)
        c.line(18 * mm, 14 * mm, w - 18 * mm, 14 * mm)
        c.setFillColor(PURPURA_MEDIO)
        c.setFont(FONTE, 8.5)
        c.drawString(18 * mm, 9 * mm, f"Diário de Bordo — Entrada {e['numero']:02d} — {e['data']}")
        c.drawRightString(w - 18 * mm, 9 * mm, f"Página {doc.page}")
        c.restoreState()

    doc = SimpleDocTemplate(str(destino), pagesize=A4, leftMargin=18 * mm, rightMargin=18 * mm,
                            topMargin=18 * mm, bottomMargin=20 * mm,
                            title=f"Diário de Bordo - Entrada {e['numero']:02d}")
    # O recuo no topo da primeira página abre espaço para o cabeçalho
    fluxo = [Spacer(1, 33 * mm), tabela(ficha(e))]
    if e.get("resumo"):
        resumo = Table([[p(e["resumo"])]], colWidths=[LARGURA])
        resumo.setStyle(TableStyle([
            ("BACKGROUND", (0, 0), (-1, -1), LILAS_CLARO),
            ("BOX", (0, 0), (-1, -1), 0.8, PURPURA_MEDIO),
            ("LEFTPADDING", (0, 0), (-1, -1), 10),
            ("TOPPADDING", (0, 0), (-1, -1), 6),
            ("BOTTOMPADDING", (0, 0), (-1, -1), 8),
        ]))
        fluxo += [Spacer(1, 10), resumo]
    for i, s in enumerate(e["secoes"], 1):
        fluxo += [CondPageBreak(35 * mm), Spacer(1, 12), faixa_secao(i, s["titulo"]), Spacer(1, 6)]
        if s.get("texto"):
            fluxo += [p(s["texto"]), Spacer(1, 4)]
        fluxo += [p(x, ITEM, bulletText="•") for x in s.get("itens", [])]
        if s.get("tabela"):
            fluxo.append(tabela(s["tabela"], s.get("cabecalho")))
        for img in s.get("imagens", []):
            caminho = RAIZ / img
            w, h = ImageReader(str(caminho)).getSize()
            escala = min(LARGURA / w, 110 * mm / h)
            fluxo += [Spacer(1, 6), Image(str(caminho), w * escala, h * escala)]
    doc.build(fluxo, onFirstPage=pagina, onLaterPages=pagina)


def gerar_txt(e, destino):
    def quebra(texto, inicial="", resto=""):
        return textwrap.wrap(str(texto), 80, initial_indent=inicial, subsequent_indent=resto)

    linha = "=" * 80
    out = [linha, f"DIÁRIO DE BORDO - ENTRADA {e['numero']:02d}", e["titulo"], linha, ""]
    for rotulo, valor in ficha(e):
        out += quebra(valor, f"{rotulo}: ", "    ")
    if e.get("resumo"):
        out += [""] + quebra(e["resumo"])
    for i, s in enumerate(e["secoes"], 1):
        titulo = f"{i}. {s['titulo'].upper()}"
        out += ["", "", titulo, "-" * len(titulo)]
        if s.get("texto"):
            out += quebra(s["texto"])
        for x in s.get("itens", []):
            out += quebra(x, "- ", "  ")
        for l in s.get("tabela", []):
            if len(l) == 2:
                out += quebra(l[1], f"- {l[0]}: ", "  ")
            else:
                out += quebra(" | ".join(l[1:]), f"- {l[0]}: ", "  ")
        for img in s.get("imagens", []):
            out.append(f"[Imagem: {img}]")
    # utf-8-sig mantém os acentos corretos em qualquer editor do Windows
    destino.write_text("\n".join(out) + "\n", encoding="utf-8-sig")


def main():
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    origem = Path(sys.argv[1]).resolve()
    e = json.loads(origem.read_text(encoding="utf-8-sig"))
    for pasta, gerar in (("pdf", gerar_pdf), ("txt", gerar_txt)):
        destino = RAIZ / pasta / f"{origem.stem}.{pasta}"
        destino.parent.mkdir(exist_ok=True)
        gerar(e, destino)
        print("Gerado:", destino)


if __name__ == "__main__":
    main()
