#!/usr/bin/env python3
"""Build standalone, indexable HTML pages from one locale catalogue and release manifest."""
from pathlib import Path
from html import escape
from urllib.parse import quote
import json
import re
from xml.etree import ElementTree as ET

ROOT = Path(__file__).resolve().parents[1]
BASE = "https://davidyork-es.github.io/RedScope-IP-Scanner/"
REPO = "https://github.com/DavidYork-es/RedScope-IP-Scanner"
SF = "https://sourceforge.net/projects/redscopeipscanner/"
# Original author-supplied screenshots are local WebP assets. Dimensions
# reserve space before loading; captions describe the actual views.
SCREENS = (
    ("scan-results.webp", 1179, 731),
    ("local-networks.webp", 1016, 597),
    ("port-settings.webp", 695, 604),
    ("public-ip.webp", 514, 355),
)
LOCALES = json.loads((ROOT / "data/locales.json").read_text(encoding="utf-8"))
MANIFEST = json.loads((ROOT / "data/releases.json").read_text(encoding="utf-8"))
RELEASES = MANIFEST["releases"]
CURRENT = next(r for r in RELEASES if r["version"] == MANIFEST["current"])
CODES = ("en", "es", "ca", "fr", "de", "it", "pt")
SECTIONS = ("features", "screenshots", "download", "documentation", "faq")
FEATURE_MARKS = ("IPv4", "TCP", "DNS", "ARP", "CSV", "LANG")
assert set(LOCALES) == set(CODES)
assert all(set(LOCALES[c]) == set(LOCALES["en"]) for c in CODES)
for r in RELEASES:
    assert re.fullmatch(r"\d+(?:\.\d+){3}", r["version"])
    assert re.fullmatch("[0-9a-f]{64}", r["sha256"])
    assert "/" not in r["zip"] and r["zip"].endswith(".zip")
    assert r["checksum"] == "SHA256SUMS.txt"

def e(value):
    """Escape every human-authored or manifest-derived value for HTML attributes/text."""
    return escape(str(value), quote=True)

def url(code):
    """English lives at the project root; every other language has its own stable URL."""
    return BASE + ("" if code == "en" else code + "/")

def relative(code, target):
    """Relative links also work in offline/local previews without a GitHub origin."""
    pre = "" if code == "en" else "../"
    return (pre + ("" if target == "en" else target + "/")) or "./"

def release_url(r):
    return REPO + "/releases/tag/v" + r["version"]

def asset_url(r, field):
    return REPO + "/releases/download/v" + r["version"] + "/" + quote(r[field])

def amount(code, number):
    value = f"{number/1000:.1f}"
    return value if code == "en" else value.replace(".", ",")

def lang_links(code):
    """Every locale is reachable via crawlable normal links, even with JS disabled."""
    return "".join(
        '<a href="' + e(relative(code,c)) + '" lang="' + c + '" hreflang="' + c + '"'
        + (' aria-current="page"' if c == code else '') + '>'
        + e(LOCALES[c]["language"]) + '</a>'
        for c in CODES
    )

def head(code, t, prefix):
    """Emit canonical URLs, all reciprocal hreflang variants, social metadata and JSON-LD."""
    title = t["title"] + " | RedScope IP Scanner"
    schema = {
        "@context": "https://schema.org",
        "@type": "SoftwareApplication",
        "name": "RedScope IP Scanner",
        "description": t["desc"],
        "url": url(code),
        "image": BASE + "assets/logo.png",
        "operatingSystem": "Windows 10, Windows 11",
        "applicationCategory": "UtilitiesApplication",
        "softwareVersion": CURRENT["version"],
        "softwareRequirements": ".NET Framework 4.8",
        "fileSize": str(CURRENT["bytes"]) + " bytes",
        "downloadUrl": asset_url(CURRENT, "zip"),
        "inLanguage": list(CODES),
        "license": REPO + "/blob/main/LICENSE",
        "author": {"@type": "Person", "name": "DavidYork", "url": "https://github.com/DavidYork-es"},
        "offers": {"@type": "Offer", "price": "0", "priceCurrency": "USD", "url": url(code) + "#download"}
    }
    alternates = "\n".join(f'<link rel="alternate" hreflang="{c}" href="{url(c)}">' for c in CODES)
    # No external scripts, fonts, screenshots or tracking.
    return f'''<!doctype html>
<html lang="{code}">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>{e(title)}</title>
<meta name="description" content="{e(t["desc"])}">
<meta name="robots" content="index, follow, max-image-preview:large">
<meta name="author" content="DavidYork">
<meta name="theme-color" content="#12233a">
<meta name="referrer" content="no-referrer">
<link rel="canonical" href="{url(code)}">
{alternates}
<link rel="alternate" hreflang="x-default" href="{BASE}">
<meta property="og:type" content="website">
<meta property="og:site_name" content="RedScope IP Scanner">
<meta property="og:title" content="{e(title)}">
<meta property="og:description" content="{e(t["desc"])}">
<meta property="og:url" content="{url(code)}">
<meta property="og:image" content="{BASE}assets/logo.png">
<meta property="og:image:alt" content="RedScope IP Scanner">
<meta name="twitter:card" content="summary">
<meta name="twitter:title" content="{e(title)}">
<meta name="twitter:description" content="{e(t["desc"])}">
<meta name="twitter:image" content="{BASE}assets/logo.png">
<link rel="icon" type="image/svg+xml" href="{prefix}assets/logo.svg">
<link rel="stylesheet" href="{prefix}assets/style.css">
<script type="application/ld+json">{json.dumps(schema, ensure_ascii=False).replace("<", "\\u003c")}</script>
<script defer src="{prefix}assets/site.js"></script>
</head>'''

def page(code):
    """Generate the complete, usable localized page. No content requires JavaScript."""
    t = LOCALES[code]
    prefix = "" if code == "en" else "../"
    r = CURRENT
    zip_url = asset_url(r, "zip")
    chk_url = asset_url(r, "checksum")
    history = "".join(
        '<li><div><strong>v' + e(h["version"]) + '</strong> <span class="release-state">'
        + e(t["current"] if h["version"] == r["version"] else t["previous"]) + '</span><br><time datetime="'
        + e(h["date"]) + '">' + e(h["date"]) + '</time></div>'
        + '<a href="' + e(release_url(h)) + '">' + e(t["releaseNotes"]) + ' →</a></li>'
        for h in RELEASES
    )
    features = "".join(
        f'<article class="feature"><span class="feature-symbol" aria-hidden="true">{symbol}</span><h3>{e(title)}</h3><p>{e(body)}</p></article>'
        for symbol,(title,body) in zip(FEATURE_MARKS,t["features"])
    )
    numbers = ("65,536", "1,024", "7") if code == "en" else ("65.536", "1.024", "7") if code in ("es","ca","de","it","pt") else ("65 536","1 024","7")
    stats = "".join(f'<div><strong>{n}</strong><span>{e(label)}</span></div>' for n,label in zip(numbers,t["stats"]))
    steps = "".join(f'<li><h3>{e(title)}</h3><p>{e(body)}</p></li>' for title,body in t["steps"])
    faq = "".join(f'<details><summary>{e(q)}</summary><p>{e(a)}</p></details>' for q,a in t["faq"])
    nav = "".join(f'<a href="#{section}">{e(label)}</a>' for section,label in zip(SECTIONS,t["nav"]))
    mirror = f'<a class="button secondary" href="{e(r["sourceforge"])}">{e(t["mirror"])}</a>' if r.get("sourceforge") else ""
    docs = REPO + ("/blob/main/README.es.md" if code == "es" else "/blob/main/README.md")
    # VirusTotal evidence belongs to one exact EXE, not the portable ZIP digest.
    # A future release without a report displays no stale detection count.
    vt = r.get("virustotal")
    vt_badge = ""
    vt_card = ""
    if vt:
        assert re.fullmatch("[0-9a-f]{64}", vt["sha256"])
        assert vt["url"] == "https://www.virustotal.com/gui/file/" + vt["sha256"]
        result = f'{vt["detections"]}/{vt["engines"]}'
        vt_badge = f'<a class="vt-hero" href="{e(vt["url"])}" target="_blank" rel="noopener noreferrer">VirusTotal: <strong>{result} {e(t["vtDetections"])}</strong> · {e(vt["observed"])} ↗</a>'
        vt_card = f"""
        <div class="vt-card">
          <div class="vt-summary"><strong class="vt-score">{result}</strong><div><h3>{e(t["vtTitle"])}</h3><span>{e(t["vtDetections"])} · {e(t["vtObserved"])} <time datetime="{e(vt["observed"])}">{e(vt["observed"])}</time></span></div></div>
          <div class="vt-file">{e(vt["file"])} · {e(t["vtFile"])}<code>{e(vt["sha256"])}</code></div>
          <p>{e(t["vtNote"])}</p><a href="{e(vt["url"])}" target="_blank" rel="noopener noreferrer">{e(t["vtReport"])} ↗</a>
        </div>"""

    # The FAQ uses the same verified report as the download card; no stale
    # numbers are shown for releases that lack their own report.
    if vt:
        faq += f'<details><summary>{e(t["vtQuestion"])}</summary><p>{e(t["vtAnswer"].format(score=result, date=vt["observed"]))} <a href="{e(vt["url"])}" target="_blank" rel="noopener noreferrer">{e(t["vtReport"])} ↗</a></p></details>'
    # Keep gallery images visible without JavaScript; enhancement converts
    # each local image into an accessible modal opener.
    gallery = "".join(
        f'<figure class="screen-tile"><button type="button" class="screen-open" aria-label="{e(t["screenEnlarge"])}: {e(caption)}" disabled><img src="{prefix}assets/screenshots/{name}" alt="{e(caption)}" width="{width}" height="{height}" loading="lazy" decoding="async"></button><figcaption>{e(caption)}</figcaption></figure>'
        for (name,width,height),caption in zip(SCREENS,t["screenCaptions"])
    )

    return head(code,t,prefix) + f'''
<body>
<a class="skip" href="#main">{e(t["skip"])}</a>
<header class="site-header">
  <div class="wrap header-inner">
    <a class="brand" href="{e(relative(code,code))}" aria-label="RedScope IP Scanner"><img src="{prefix}assets/logo.svg" width="40" height="40" alt=""><span>RedScope <small>IP SCANNER</small></span></a>
    <nav class="main-nav" aria-label="{e(t["nav"][0])}">{nav}</nav>
    <details class="locale-picker"><summary aria-label="{e(t["langLabel"])}"><span aria-hidden="true">◎</span> {e(t["language"])} <span aria-hidden="true">▾</span></summary><div class="locale-menu">{lang_links(code)}</div></details>
  </div>
</header>
<main id="main">
<section class="hero">
  <div class="wrap hero-grid">
    <div class="hero-copy">
      <a class="release-pill" href="#download"><span class="status-dot"></span> {e(t["latest"])} · v{e(r["version"])}</a>
      <h1>{e(t["title"])}</h1>
      <p class="hero-lead">{e(t["intro"])}</p>
      <div class="actions"><a class="button primary" href="{e(zip_url)}"><span aria-hidden="true">↓</span> {e(t["download"])}</a><a class="button outline-light" href="{REPO}">{e(t["source"])} <span aria-hidden="true">↗</span></a></div>
      <p class="requirements">{e(t["requirements"])}</p>{vt_badge}
    </div>
    <figure class="network-art">
      <div class="network-heading"><span class="status-dot"></span>{e(t["diagram"])}</div>
      <div class="network-grid" aria-hidden="true"><div class="network-node node-a"><b>IPv4</b><span>{e(t["device"])}</span></div><div class="network-node node-b"><b>TCP</b><span>{e(t["ports"])}</span></div><div class="network-centre"><img src="{prefix}assets/logo.svg" width="116" height="116" alt=""></div><div class="network-node node-c"><b>LAN</b><span>{e(t["local"])}</span></div><div class="network-node node-d"><b>IP</b><span>{e(t["public"])}</span></div></div>
      <figcaption>{e(t["diagramNote"])}</figcaption>
    </figure>
  </div>
</section>
<div class="stats-bar"><div class="wrap stats">{stats}</div></div>
<section class="section wrap" id="features">
  <h2>{e(t["featuresTitle"])}</h2><div class="feature-grid">{features}</div>
</section>
<section class="section screenshot-section" id="screenshots"><div class="wrap">
  <h2>{e(t["screensTitle"])}</h2><p>{e(t["screensText"])}</p>
  <div class="screen-gallery">{gallery}</div>
  <dialog class="screen-dialog" id="screen-dialog" aria-label="{e(t["screensTitle"])}">
    <div class="screen-dialog-bar"><span id="screen-dialog-caption"></span><button type="button" class="screen-close" aria-label="{e(t["screenClose"])}">×</button></div>
    <div class="screen-dialog-body"></div>
  </dialog>
</div></section>
<section class="section wrap" id="download"><div class="download-grid">
  <article class="download-card"><h2>{e(t["downloadTitle"])}</h2><p>{e(t["downloadIntro"])}</p><div class="release-meta"><span class="release-number">v{e(r["version"])}</span><span class="release-state">{e(t["current"])}</span></div><p class="file-info">{e(t["package"])} · {amount(code,r["bytes"])} kB · <time datetime="{e(r["date"])}">{e(r["date"])}</time></p>
  <div class="actions"><a class="button primary" href="{e(zip_url)}">↓ {e(t["download"])}</a>{mirror}</div>
  <div class="hash-box"><div class="hash-label"><strong>{e(t["checksum"])}</strong><button class="copy-button" type="button" hidden id="copy-hash" data-copied="{e(t["copied"])}" data-fail="{e(t["copyFail"])}">{e(t["copy"])}</button></div><code id="zip-hash">{e(r["sha256"])}</code><span id="copy-status" role="status"></span></div>
  <div class="link-row"><a href="{e(chk_url)}">{e(t["checksumFile"])}</a><a href="{e(release_url(r))}">{e(t["releaseNotes"])}</a></div>{vt_card}</article>
  <aside class="history-card"><h2>{e(t["history"])}</h2><ul class="history-list">{history}</ul><a href="{REPO}/releases">GitHub Releases ↗</a></aside>
</div>
<aside class="community-card" id="community"><div><h2>{e(t["communityTitle"])}</h2><p>{e(t["communityText"])}</p></div><div class="community-actions"><a class="button star-button" href="{REPO}" target="_blank" rel="noopener noreferrer"><span aria-hidden="true">☆</span> {e(t["star"])} ↗</a><a class="button secondary" href="{SF}reviews/" target="_blank" rel="noopener noreferrer">{e(t["review"])} ↗</a></div></aside>
</section>
<section class="section docs-section" id="documentation"><div class="wrap"><h2>{e(t["docsTitle"])}</h2><ol class="steps">{steps}</ol><a class="text-link" href="{e(docs)}">{e(t["docsLink"])} ↗</a><div class="note"><h3>{e(t["limitsTitle"])}</h3><p>{e(t["limits"])}</p></div></div></section>
<section class="section wrap" id="privacy"><h2>{e(t["trustTitle"])}</h2><div class="trust-grid"><article class="trust"><h3>{e(t["privacyTitle"])}</h3><p>{e(t["privacy"])}</p></article><article class="trust"><h3>{e(t["securityTitle"])}</h3><p>{e(t["security"])}</p><p class="small">{e(t["verify"])}</p><pre><code>Get-FileHash -Algorithm SHA256 -LiteralPath "{e(r["zip"])}"</code></pre></article></div></section>
<section class="section faq-section" id="faq"><div class="wrap faq-wrap"><h2>{e(t["faqTitle"])}</h2><div class="faq-list">{faq}</div></div></section>
</main>
<footer class="site-footer"><div class="wrap footer-grid"><div><a class="brand footer-brand" href="{e(relative(code,code))}"><img src="{prefix}assets/logo.svg" width="36" height="36" alt=""><span>RedScope <small>IP SCANNER</small></span></a><p>{e(t["footer"])}</p><p>{e(t["author"])} · © 2026 DavidYork</p></div><div class="footer-links"><a href="{REPO}">GitHub</a><a href="{SF}">SourceForge</a><a href="{REPO}/blob/main/LICENSE">{e(t["license"])}</a><a href="#privacy">{e(t["privacyLink"])}</a><a href="{prefix}sitemap.xml">{e(t["sitemap"])}</a></div><nav class="footer-languages" aria-label="{e(t["langLabel"])}">{lang_links(code)}</nav></div></footer>
</body></html>
'''

def write_sitemap():
    """Publish only canonical, public URLs and reciprocal alternates."""
    ns = "http://www.sitemaps.org/schemas/sitemap/0.9"
    xhtml = "http://www.w3.org/1999/xhtml"
    ET.register_namespace("", ns)
    ET.register_namespace("xhtml", xhtml)
    root = ET.Element(f"{{{ns}}}urlset")
    for code in CODES:
        item = ET.SubElement(root, f"{{{ns}}}url")
        ET.SubElement(item, f"{{{ns}}}loc").text = url(code)
        for alternate in CODES + ("x-default",):
            ET.SubElement(item, f"{{{xhtml}}}link", {"rel":"alternate", "hreflang":alternate, "href":url("en" if alternate=="x-default" else alternate)})
    ET.indent(root)
    ET.ElementTree(root).write(ROOT/"sitemap.xml", encoding="utf-8", xml_declaration=True)

def build():
    """Write all seven pages deterministically and a safe project-level 404."""
    for code in CODES:
        path = ROOT / ("index.html" if code=="en" else code+"/index.html")
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(page(code),encoding="utf-8")
    write_sitemap()
    (ROOT / "404.html").write_text(f'''<!doctype html><html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><meta name="robots" content="noindex"><title>Not found | RedScope</title><link rel="stylesheet" href="{BASE}assets/style.css"></head><body><main class="wrap section"><img src="{BASE}assets/logo.svg" width="80" height="80" alt="RedScope"><h1>Page not found</h1><a class="button dark" href="{BASE}">Back to home</a></main></body></html>''',encoding="utf-8")
    (ROOT / ".nojekyll").touch()

if __name__ == "__main__":
    build()
