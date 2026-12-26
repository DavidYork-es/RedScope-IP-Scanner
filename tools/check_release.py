#!/usr/bin/env python3
"""Read the latest stable PUBLIC GitHub release. Never publish or mutate a release."""
import json
import re
from urllib.request import Request, urlopen

API = "https://api.github.com/repos/DavidYork-es/RedScope-IP-Scanner/releases/latest"

def check():
    # No authentication: only public release metadata is needed.
    req = Request(API, headers={"Accept": "application/vnd.github+json",
                                "User-Agent": "RedScope-website-release-check"})
    with urlopen(req, timeout=20) as response:
        release = json.load(response)
    if release["draft"] or release["prerelease"]:
        raise ValueError("Not a public stable release")
    version = release["tag_name"].removeprefix("v")
    if not re.fullmatch(r"\d+(?:\.\d+){3}", version):
        raise ValueError("Unexpected release tag")
    zips = [a for a in release["assets"] if a["name"].lower().endswith(".zip")]
    checksums = [a for a in release["assets"] if a["name"] == "SHA256SUMS.txt"]
    if len(zips) != 1 or len(checksums) != 1:
        raise ValueError("Review release manually: expected one ZIP and one checksum file")
    asset = zips[0]
    digest = (asset.get("digest") or "").removeprefix("sha256:")
    if not re.fullmatch("[0-9a-f]{64}", digest):
        raise ValueError("No verifiable SHA-256 package digest in GitHub metadata")
    # Print a candidate manifest record rather than claiming that SourceForge
    # already hosts the same release. The maintainer confirms that separately.
    print(json.dumps({"version": version, "date": release["published_at"][:10],
                      "zip": asset["name"], "bytes": asset["size"], "sha256": digest,
                      "checksum": checksums[0]["name"], "sourceforge": None}, indent=2))

if __name__ == "__main__":
    check()
