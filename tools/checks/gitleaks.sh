#!/bin/sh
# Looks for passwords and keys in commits: gitleaks.sh origin/main..HEAD
# Downloads Gitleaks into the .git folder the first time. For Linux; on Windows, use Git's commit hooks instead.
set -eu
version=8.30.1
sum=551f6fc83ea457d62a0d98237cbad105af8d557003051f41f3e7ca7b3f2470eb
folder="$(git rev-parse --git-common-dir)/gitleaks-$version"
if [ ! -x "$folder/gitleaks" ]; then
  mkdir -p "$folder"
  curl -sSfL --retry 3 -o "$folder/gitleaks.tar.gz" "https://github.com/gitleaks/gitleaks/releases/download/v$version/gitleaks_${version}_linux_x64.tar.gz"
  echo "$sum  $folder/gitleaks.tar.gz" | sha256sum -c --quiet
  tar -xzf "$folder/gitleaks.tar.gz" -C "$folder" gitleaks
fi
# Gitleaks itself doesn't fail if the range is wrong
git rev-list "$1" > /dev/null
"$folder/gitleaks" git --log-opts="$1" --redact --no-banner --verbose
