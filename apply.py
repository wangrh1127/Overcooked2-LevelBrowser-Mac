"""Build a separate source tree from the pinned upstream and this overlay."""
import argparse
import hashlib
import json
from pathlib import Path
from tempfile import TemporaryDirectory

ROOT = Path(__file__).resolve().parent


def verify(data, expected, path):
    if hashlib.sha256(data).hexdigest() != expected:
        raise SystemExit(f"Source mismatch: {path}. Check upstream commit and line endings.")


def apply(source, dest):
    manifest = json.loads((ROOT / 'manifest.json').read_text(encoding='utf-8'))
    expected = {name for name, entry in manifest.items() if 'source' in entry}
    actual = {p.relative_to(source).as_posix() for p in source.rglob('*.cs')}
    if actual != expected:
        raise SystemExit("Unexpected source tree. Pass the unmodified upstream src directory.")
    if dest.exists():
        raise SystemExit(f"Output already exists: {dest}. Choose a new directory.")
    dest.parent.mkdir(parents=True, exist_ok=True)
    with TemporaryDirectory(dir=dest.parent) as temp:
        stage = Path(temp) / 'src'
        for name, entry in manifest.items():
            if 'source' in entry:
                data = (source / name).read_bytes()
                verify(data, entry['source'], name)
                if 'edits' in entry:
                    edits = entry['edits']
                    lines = data.splitlines(keepends=True)
                    # Offsets refer to the original file. Edit from the end.
                    for change in reversed(edits):
                        start = change['line']
                        end = start + change['remove']
                        lines[start:end] = [s.encode() for s in change['insert']]
                    data = b''.join(lines)
            else:
                data = (ROOT / Path(name).name).read_bytes()
            verify(data, entry['result'], name)
            target = stage / name
            target.parent.mkdir(parents=True, exist_ok=True)
            target.write_bytes(data)
        stage.rename(dest)
    print(f"Verified {len(manifest)} files in {dest}")


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('source', type=Path, help='upstream src directory')
    parser.add_argument('destination', type=Path, help='new output directory')
    args = parser.parse_args()
    apply(args.source, args.destination)
