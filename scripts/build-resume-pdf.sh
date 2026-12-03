#!/usr/bin/env bash
# Print the built /resume/ page over public/resume.pdf.
# That file is Andrew's published résumé. This replaces it.
# Requires Google Chrome. Run after `npm run build`, and only
# when you mean to replace public/resume.pdf. Set OVERWRITE_RESUME_PDF=1.
set -euo pipefail
if [[ "${OVERWRITE_RESUME_PDF:-}" != 1 ]]; then
  echo "Refusing to replace public/resume.pdf. Set OVERWRITE_RESUME_PDF=1 to print /resume/ over it." >&2
  exit 1
fi
root="$(cd "$(dirname "$0")/.." && pwd)"
port="${PORT:-4177}"
cd "$root"
if [[ ! -f dist/resume/index.html ]]; then
  npm run build
fi
python3 -m http.server "$port" --bind 127.0.0.1 --directory dist >/tmp/resume-pdf-server.log 2>&1 &
server=$!
cleanup() { kill "$server" >/dev/null 2>&1 || true; }
trap cleanup EXIT
for _ in 1 2 3 4 5 6 7 8 9 10; do
  if curl -sf -o /dev/null "http://127.0.0.1:${port}/resume/"; then
    break
  fi
  sleep 0.2
done
# Chrome often stays open after the PDF is written. timeout lets the script finish.
timeout 25 google-chrome --headless=new --disable-gpu --no-sandbox --no-pdf-header-footer \
  --print-to-pdf="${root}/public/resume.pdf" \
  "http://127.0.0.1:${port}/resume/" || true
if [[ ! -s "${root}/public/resume.pdf" ]]; then
  echo "PDF was not written" >&2
  exit 1
fi
echo "wrote ${root}/public/resume.pdf"
