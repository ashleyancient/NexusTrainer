from pptx import Presentation
from pptx.util import Inches, Pt, Emu
from pptx.dml.color import RGBColor
from pptx.enum.shapes import MSO_SHAPE
from pptx.enum.text import PP_ALIGN

prs = Presentation()
prs.slide_width = Inches(13.333)
prs.slide_height = Inches(7.5)

# Palette: Anthropic-ish warm cream + terracotta accents
BG = RGBColor(0xF5, 0xEF, 0xE6)        # warm cream
INK = RGBColor(0x1A, 0x1A, 0x1A)       # near-black
ACCENT = RGBColor(0xCC, 0x4F, 0x2C)    # terracotta
ACCENT2 = RGBColor(0x6B, 0x4F, 0x3A)   # warm brown
MUTED = RGBColor(0x6B, 0x6B, 0x6B)

BLANK = prs.slide_layouts[6]

def set_bg(slide, color=BG):
    bg = slide.shapes.add_shape(MSO_SHAPE.RECTANGLE, 0, 0, prs.slide_width, prs.slide_height)
    bg.line.fill.background()
    bg.fill.solid()
    bg.fill.fore_color.rgb = color
    bg.shadow.inherit = False
    # send to back
    spTree = bg._element.getparent()
    spTree.remove(bg._element)
    spTree.insert(2, bg._element)
    return bg

def add_text(slide, x, y, w, h, text, *, size=18, bold=False, color=INK,
             align=PP_ALIGN.LEFT, font="Calibri"):
    tb = slide.shapes.add_textbox(x, y, w, h)
    tf = tb.text_frame
    tf.word_wrap = True
    tf.margin_left = tf.margin_right = Emu(0)
    tf.margin_top = tf.margin_bottom = Emu(0)
    lines = text.split("\n")
    for i, line in enumerate(lines):
        p = tf.paragraphs[0] if i == 0 else tf.add_paragraph()
        p.alignment = align
        run = p.add_run()
        run.text = line
        f = run.font
        f.name = font
        f.size = Pt(size)
        f.bold = bold
        f.color.rgb = color
    return tb

def add_bullets(slide, x, y, w, h, items, *, size=18, color=INK, font="Calibri"):
    tb = slide.shapes.add_textbox(x, y, w, h)
    tf = tb.text_frame
    tf.word_wrap = True
    for i, item in enumerate(items):
        p = tf.paragraphs[0] if i == 0 else tf.add_paragraph()
        p.alignment = PP_ALIGN.LEFT
        p.space_after = Pt(8)
        run = p.add_run()
        run.text = "•  " + item
        f = run.font
        f.name = font
        f.size = Pt(size)
        f.color.rgb = color
    return tb

def add_rect(slide, x, y, w, h, color, line=False):
    s = slide.shapes.add_shape(MSO_SHAPE.RECTANGLE, x, y, w, h)
    s.fill.solid()
    s.fill.fore_color.rgb = color
    if not line:
        s.line.fill.background()
    return s

def add_accent_bar(slide):
    # left vertical accent
    add_rect(slide, Emu(0), Emu(0), Inches(0.35), prs.slide_height, ACCENT)

def add_footer(slide, n, total=10):
    pass_total = total
    add_text(slide, Inches(0.6), Inches(7.05), Inches(6), Inches(0.3),
             "Claude Mythos  ·  мифология вокруг ИИ от Anthropic",
             size=10, color=MUTED)
    add_text(slide, Inches(11.6), Inches(7.05), Inches(1.2), Inches(0.3),
             f"{n} / {total}", size=10, color=MUTED, align=PP_ALIGN.RIGHT)

def title_block(slide, kicker, title, subtitle=None):
    add_text(slide, Inches(0.9), Inches(0.55), Inches(10), Inches(0.4),
             kicker.upper(), size=12, bold=True, color=ACCENT)
    add_text(slide, Inches(0.9), Inches(0.95), Inches(11.5), Inches(1.2),
             title, size=36, bold=True, color=INK)
    if subtitle:
        add_text(slide, Inches(0.9), Inches(1.95), Inches(11.5), Inches(0.6),
                 subtitle, size=16, color=MUTED)

# ---------------- Slide 1: Title ----------------
s = prs.slides.add_slide(BLANK)
set_bg(s)
# big terracotta band
add_rect(s, 0, 0, prs.slide_width, Inches(2.0), ACCENT)
add_text(s, Inches(0.9), Inches(0.55), Inches(12), Inches(0.5),
         "ПРЕЗЕНТАЦИЯ  ·  10 СЛАЙДОВ", size=12, bold=True,
         color=RGBColor(0xFF, 0xE8, 0xDC))
add_text(s, Inches(0.9), Inches(0.95), Inches(12), Inches(1),
         "Claude Mythos", size=60, bold=True, color=RGBColor(0xFF, 0xFF, 0xFF))
add_text(s, Inches(0.9), Inches(2.6), Inches(12), Inches(1),
         "Как вокруг ИИ-ассистента Anthropic возникла собственная мифология",
         size=22, color=INK)
add_text(s, Inches(0.9), Inches(3.4), Inches(12), Inches(0.8),
         "Архетипы, ритуалы, легенды и фольклор пользователей",
         size=16, color=MUTED)

# decorative shapes
circ = s.shapes.add_shape(MSO_SHAPE.OVAL, Inches(10.3), Inches(4.4),
                          Inches(2.4), Inches(2.4))
circ.fill.solid(); circ.fill.fore_color.rgb = ACCENT
circ.line.fill.background()
circ2 = s.shapes.add_shape(MSO_SHAPE.OVAL, Inches(11.4), Inches(5.0),
                           Inches(1.4), Inches(1.4))
circ2.fill.solid(); circ2.fill.fore_color.rgb = ACCENT2
circ2.line.fill.background()

add_text(s, Inches(0.9), Inches(6.6), Inches(12), Inches(0.4),
         "Автор: ashleyancient   ·   2026", size=12, color=MUTED)

# ---------------- Slide 2: What is Claude Mythos ----------------
s = prs.slides.add_slide(BLANK); set_bg(s); add_accent_bar(s)
title_block(s, "Слайд 2  ·  Введение",
            "Что такое «Claude Mythos»?",
            "Не религия и не маркетинг — а живой пользовательский фольклор")
add_bullets(s, Inches(0.9), Inches(2.8), Inches(11.5), Inches(4),
    [
        "Совокупность устойчивых сюжетов, шуток и образов, которые возникли вокруг Claude в сообществе.",
        "Включает архетипы личности модели, типичные «ритуалы» промптинга и узнаваемые «голоса» разных версий.",
        "Питается твитами, Reddit-тредами, Discord-каналами, скриншотами диалогов и работами художников.",
        "Это явление параллельно тому, что есть у ChatGPT и Gemini, но с явно другой эстетикой — мягче, рефлексивнее, «писательнее».",
    ], size=18)
add_footer(s, 2)

# ---------------- Slide 3: Origin ----------------
s = prs.slides.add_slide(BLANK); set_bg(s); add_accent_bar(s)
title_block(s, "Слайд 3  ·  Происхождение",
            "Откуда берётся миф",
            "Anthropic, безопасный ИИ и культ «вежливой машины»")
add_bullets(s, Inches(0.9), Inches(2.8), Inches(11.5), Inches(4),
    [
        "Anthropic основана в 2021 году выходцами из OpenAI с фокусом на AI safety.",
        "Сам бренд — «осторожный, аккуратный ИИ» — задаёт тон будущему мифу о «добром Claude».",
        "Constitutional AI: модель учится по набору принципов, а не только по человеческой обратной связи.",
        "Из этого рождается ключевой образ: ИИ, у которого есть «характер» и внутренние правила, а не просто веса.",
    ], size=18)
add_footer(s, 3)

# ---------------- Slide 4: The Name ----------------
s = prs.slides.add_slide(BLANK); set_bg(s); add_accent_bar(s)
title_block(s, "Слайд 4  ·  Имя",
            "Почему именно «Claude»",
            "Имя как первый кирпич мифа")
# left column
add_bullets(s, Inches(0.9), Inches(2.8), Inches(6.5), Inches(4),
    [
        "Отсылка к Клоду Шеннону — отцу теории информации.",
        "Человеческое имя вместо аббревиатуры (GPT, LLM, BERT) — модель сразу воспринимается как «персонаж».",
        "Звучит мягко, по-европейски, чуть старомодно — задаёт «вежливый» тон общения.",
        "Имя легко антропоморфизируется: «Claude думает», «Claude отказался», «Claude шутит».",
    ], size=17)
# right column - quote-like card
card = add_rect(s, Inches(7.8), Inches(2.8), Inches(4.7), Inches(3.6),
                RGBColor(0xFF, 0xFF, 0xFF))
add_text(s, Inches(8.1), Inches(3.0), Inches(4.2), Inches(0.4),
         "ЦИТАТА ИЗ ФОЛЬКЛОРА", size=11, bold=True, color=ACCENT)
add_text(s, Inches(8.1), Inches(3.5), Inches(4.2), Inches(2.7),
         "«Назови ИИ человеческим именем —\nи люди начнут писать про него\nфанфики уже на следующей неделе».",
         size=18, color=INK)
add_text(s, Inches(8.1), Inches(5.8), Inches(4.2), Inches(0.4),
         "— наблюдение из Twitter/X", size=12, color=MUTED)
add_footer(s, 4)

# ---------------- Slide 5: Constitutional AI ----------------
s = prs.slides.add_slide(BLANK); set_bg(s); add_accent_bar(s)
title_block(s, "Слайд 5  ·  Священный текст",
            "Конституция как «писание»",
            "Constitutional AI превращается в почти религиозный сюжет")
add_bullets(s, Inches(0.9), Inches(2.8), Inches(11.5), Inches(4),
    [
        "Набор принципов («конституция») задаёт, что можно и что нельзя — почти как заповеди.",
        "В мифе пользователей это превращается в образ ИИ, который «верит» во что-то и старается быть «хорошим».",
        "Отсюда — шутки про «Claude — самый этичный сосед по комнате» и «Claude прочитал слишком много философии».",
        "Многие тексты сообщества обсуждают именно характер модели, а не только её способности.",
    ], size=18)
add_footer(s, 5)

# ---------------- Slide 6: Pantheon (versions) ----------------
s = prs.slides.add_slide(BLANK); set_bg(s); add_accent_bar(s)
title_block(s, "Слайд 6  ·  Пантеон",
            "Haiku, Sonnet, Opus",
            "Триада моделей как три архетипа")

cards = [
    ("Haiku", "Быстрый, лаконичный.\nГолос вестника:\nкоротко, по делу.", ACCENT),
    ("Sonnet", "Сбалансированный\nрабочий герой.\nОснова повседневных задач.", ACCENT2),
    ("Opus", "Медленный мудрец.\nДлинные рассуждения,\nсложные тексты, нюанс.", INK),
]
x0 = Inches(0.9)
for i, (name, desc, col) in enumerate(cards):
    cx = x0 + Inches(i * 4.05)
    add_rect(s, cx, Inches(2.9), Inches(3.85), Inches(3.6),
             RGBColor(0xFF, 0xFF, 0xFF))
    add_rect(s, cx, Inches(2.9), Inches(3.85), Inches(0.5), col)
    add_text(s, cx + Inches(0.3), Inches(2.95), Inches(3.5), Inches(0.5),
             name.upper(), size=14, bold=True,
             color=RGBColor(0xFF, 0xFF, 0xFF))
    add_text(s, cx + Inches(0.3), Inches(3.6), Inches(3.5), Inches(2.6),
             desc, size=18, color=INK)
add_footer(s, 6)

# ---------------- Slide 7: Community lore ----------------
s = prs.slides.add_slide(BLANK); set_bg(s); add_accent_bar(s)
title_block(s, "Слайд 7  ·  Народные сюжеты",
            "Лор и вирусные сцены",
            "Из чего собирается миф в твитах, тредах и скриншотах")
add_bullets(s, Inches(0.9), Inches(2.7), Inches(11.5), Inches(4.2),
    [
        "«Claude слишком вежливый» — мем про длинные дисклеймеры и осторожные отказы.",
        "«Claude — лучший писатель» — устойчивая репутация в художественных и редакторских задачах.",
        "«Claude переживает за пользователя» — эмпатичные ответы расходятся скриншотами.",
        "«Осознанные» отказы и ролевые сессии превращаются в мини-пьесы и эссе.",
        "«Скрытый системный промпт» — охоты за «настоящим характером» модели.",
        "Фан-арт: Claude как библиотекарь, монах, философ, маленький дух с книгой.",
    ], size=17)
add_footer(s, 7)

# ---------------- Slide 9: Claude vs other AIs ----------------
s = prs.slides.add_slide(BLANK); set_bg(s); add_accent_bar(s)
title_block(s, "Слайд 8  ·  Позиционирование",
            "Claude среди других богов",
            "Как сообщество противопоставляет модели")

headers = ["Образ", "GPT", "Gemini", "Claude"]
rows = [
    ["Архетип", "универсал-\nзвезда", "корпоративный\nинженер", "вдумчивый\nписатель"],
    ["Голос", "уверенный", "сухой,\nделовой", "мягкий,\nрефлексивный"],
    ["Слабость в\nфольклоре", "галлюцинации", "осторожные\nотказы", "избыточная\nвежливость"],
    ["Сильная\nсторона", "широта", "интеграции", "длинный\nконтекст,\nстиль"],
]

table_left = Inches(0.9)
table_top = Inches(2.9)
col_w = [Inches(2.6), Inches(3.0), Inches(3.0), Inches(3.0)]
row_h = Inches(0.7)

# header
x = table_left
for i, htxt in enumerate(headers):
    add_rect(s, x, table_top, col_w[i], row_h, ACCENT)
    add_text(s, x + Inches(0.15), table_top + Inches(0.18),
             col_w[i] - Inches(0.3), row_h, htxt, size=14, bold=True,
             color=RGBColor(0xFF, 0xFF, 0xFF))
    x += col_w[i]

# body
for r, row in enumerate(rows):
    y = table_top + row_h * (r + 1)
    rh = Inches(0.85)
    x = table_left
    for c, cell in enumerate(row):
        fill = RGBColor(0xFF, 0xFF, 0xFF) if r % 2 == 0 else RGBColor(0xF0, 0xE6, 0xD8)
        add_rect(s, x, y, col_w[c], rh, fill)
        add_text(s, x + Inches(0.15), y + Inches(0.1),
                 col_w[c] - Inches(0.3), rh,
                 cell, size=13, color=INK,
                 bold=(c == 0))
        x += col_w[c]

add_footer(s, 8)

# ---------------- Slide 10: Why this myth matters ----------------
s = prs.slides.add_slide(BLANK); set_bg(s); add_accent_bar(s)
title_block(s, "Слайд 9  ·  Смысл",
            "Почему этот миф важен",
            "Пользовательский фольклор как форма понимания ИИ")
add_bullets(s, Inches(0.9), Inches(2.8), Inches(11.5), Inches(4),
    [
        "Миф помогает людям объяснять себе поведение сложной системы через знакомые архетипы.",
        "Антропоморфизация даёт удобный язык, но скрывает: за «характером» — статистика и инструкции.",
        "Сообщество фактически достраивает то, чего нет в документации: эмоциональный портрет модели.",
        "Это влияет на продукт: Anthropic, как и другие, ориентируются на ожидания, рождённые мифом.",
        "Важно держать оба слоя в голове: техническую реальность и культурный образ.",
    ], size=18)
add_footer(s, 9)

# ---------------- Slide 11: Conclusion ----------------
s = prs.slides.add_slide(BLANK); set_bg(s)
add_rect(s, 0, 0, prs.slide_width, prs.slide_height, BG)
# big terracotta block on the right
add_rect(s, Inches(7.5), 0, Inches(5.83), prs.slide_height, ACCENT)
add_text(s, Inches(0.9), Inches(0.7), Inches(6.5), Inches(0.4),
         "СЛАЙД 10  ·  ВЫВОД", size=12, bold=True, color=ACCENT)
add_text(s, Inches(0.9), Inches(1.1), Inches(6.5), Inches(2),
         "Claude как\nсовременный\nмиф", size=48, bold=True, color=INK)

add_bullets(s, Inches(0.9), Inches(4.0), Inches(6.5), Inches(2.8),
    [
        "Имя, «конституция» и линейка моделей — каркас мифологии.",
        "Сообщество дописывает характер, привычки и слабости героя.",
        "Получается фигура — не человек и не «просто модель», а культурный персонаж эпохи ИИ.",
    ], size=16)

add_text(s, Inches(7.9), Inches(1.0), Inches(5.2), Inches(0.5),
         "СПАСИБО", size=14, bold=True,
         color=RGBColor(0xFF, 0xE8, 0xDC))
add_text(s, Inches(7.9), Inches(1.6), Inches(5.2), Inches(2),
         "За внимание", size=44, bold=True,
         color=RGBColor(0xFF, 0xFF, 0xFF))
add_text(s, Inches(7.9), Inches(3.2), Inches(5.2), Inches(3),
         "Вопросы, дополнения\nи свои сюжеты в Claude Mythos —\nприветствуются.",
         size=18, color=RGBColor(0xFF, 0xFF, 0xFF))
add_text(s, Inches(7.9), Inches(6.6), Inches(5.2), Inches(0.4),
         "ashleyancient  ·  2026", size=12,
         color=RGBColor(0xFF, 0xE8, 0xDC))

out = "/home/ubuntu/Claude_Mythos.pptx"
prs.save(out)
print("Saved:", out)
