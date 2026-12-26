# RedScope IP Scanner — official website

Website v1.2.0, maintained by DavidYork.

This branch publishes the official RedScope site at
https://davidyork-es.github.io/RedScope-IP-Scanner/ using GitHub Pages from the
root of `gh-pages`. It contains no application source or binary distributions.
GitHub Releases is the authoritative source for portable ZIP files and checksums.

## Maintain the website

- `data/releases.json`: verified public release metadata, ZIP names, SHA-256
  digests and explicitly confirmed SourceForge mirror URLs.
- `data/locales.json`: all localized content for English, Spanish, Catalan,
  French, German, Italian and Portuguese.
- `tools/build.py`: generates seven independent, indexable HTML pages and
  the sitemap using only Python 3's standard library.
- `assets/`: the project's published logo, stylesheet and progressive enhancement script.

To check the latest stable public release, run `python3 tools/check_release.py`.
Review its metadata and confirm any mirror before editing the manifest. Then
run `python3 tools/build.py`, review the pages, commit only to `gh-pages`.
Do not change the application's version, source, release assets or default branch.
All release links and structured data are generated from the same manifest.
Update the site version and `version.mod` for website changes.

No build service or package manager is required. Preview with
`python3 -m http.server 8000` from the directory of this branch.

## Search indexing

Each page has its own canonical URL, reciprocal hreflang, translated
metadata, social metadata and a SoftwareApplication structured-data entry.
Submit the sitemap:
https://davidyork-es.github.io/RedScope-IP-Scanner/sitemap.xml

For Google Search Console use the URL-prefix property at the project URL.
For Bing Webmaster Tools use the same project URL. Add a verification file
or meta tag only when an authorized verification token is available. The
robots.txt file can only apply at the host root
(`https://davidyork-es.github.io/robots.txt`), not this project subdirectory.
No misleading project-level robots.txt is provided.

## Privacy and screenshots

The website contains no first-party cookies, analytics, external fonts or
third-party JavaScript. The four author-supplied earlier-edition screenshots are served locally from
`assets/screenshots/`. Thumbnails enlarge in an accessible native dialog.
They are not labelled as screenshots of the current edition.
Links lead to the official release, documentation and SourceForge project.
GitHub and SourceForge have their own service privacy policies.

## Release-specific evidence and community

A VirusTotal report can be recorded in the corresponding release entry as
`virustotal` (EXE SHA-256, report URL, filename, detections, engine count,
observation date). This is separate from the ZIP hash. A new release starts
without a report until one is supplied and reviewed. The localized FAQ uses
the same report evidence and is omitted if the current release has no report. Community buttons link to
GitHub stars and SourceForge reviews; votes are registered by those official
services, not in this static website.
