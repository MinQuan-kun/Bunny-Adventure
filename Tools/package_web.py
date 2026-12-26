"""Package the output of WebGLBuilder.BuildForWeb with Python 3."""
import gzip
from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED

root = Path(__file__).resolve().parents[1]
builds = root / "Builds"
web = builds / "BunnyAdventure-Web"
prefix = "Build/BunnyAdventure-Web"
files = {
    "index.html": root / "Tools/index.html",
    "Logo.png": root / "Assets/Scenery/Logo.png",
    prefix + ".loader.js": web / (prefix + ".loader.js"),
}
headers = ["/index.html", "  Cache-Control: no-cache"]
for extension, mime in [
    ("data", "application/octet-stream"),
    ("framework.js", "application/javascript"),
    ("wasm", "application/wasm"),
]:
    name = f"{prefix}.{extension}.unityweb"
    files[name] = web / name
    with gzip.open(files[name]) as source:
        magic = source.read(4)
        if extension == "wasm" and magic != b"\0asm":
            raise ValueError("Invalid WebAssembly file")
        while source.read(1024 * 1024):
            pass  # Verify gzip checksum before packaging.
    headers.extend([f"/{name}", f"  Content-Type: {mime}", "  Content-Encoding: gzip"])
for path in (web / "StreamingAssets").rglob("*"):
    if path.is_file():
        files[path.relative_to(web).as_posix()] = path
for platform in ("ItchIO", "Netlify"):
    output = builds / f"BunnyAdventure-{platform}.zip"
    with ZipFile(output, "w", ZIP_DEFLATED) as archive:
        for name, path in files.items():
            archive.write(path, name)
        if platform == "Netlify":
            archive.writestr("_headers", "\n".join(headers) + "\n")
    with ZipFile(output) as archive:
        if archive.testzip() is not None:
            raise ValueError(f"Corrupt ZIP: {output}")
    print(output, output.stat().st_size, "bytes")
