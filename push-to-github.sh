#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "$0")"

if ! command -v git &>/dev/null; then
  echo "Git is not installed. Install it first:"
  echo "  sudo apt install git"
  exit 1
fi

if [ ! -d .git ]; then
  git init -b main
fi

git add .
git status

if git diff --cached --quiet; then
  echo "Nothing to commit."
else
  git commit -m "$(cat <<'EOF'
Add Naukri Clone ASP.NET Core Web API.

Implements 62 REST endpoints for job seekers, recruiters, and admin with JWT auth, EF Core, and SQLite.
EOF
)"
fi

if ! git remote get-url origin &>/dev/null; then
  git remote add origin https://github.com/createwithathuldas/naukri-api.git
fi

git push -u origin main
