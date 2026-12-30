#!/bin/sh
# Tries tools/checks/private-words.sh on commits in a new repository, with made-up private words
set -eu
check="$(cd "$(dirname "$0")/.." && pwd)/tools/checks/private-words.sh"
folder=$(mktemp -d)
trap 'rm -rf "${folder:?}"' EXIT
export GIT_CONFIG_NOSYSTEM=1 GIT_CONFIG_GLOBAL=/dev/null
export PRIVATE_WORDS="$(printf 'ZebraFish\r\n\nTwo Words\n')"
git init -q -b main "$folder/repo"
cd "$folder/repo"
git config user.name Tester
git config user.email tester@example.com
commit() { git add . && git commit -q --allow-empty -m "$1"; }
printf 'start\n' > d.txt; commit Start

failed=0
# Name of the test, what the check should exit with, and what it should say. It must never show the word.
expect() {
  code=0
  sh "$check" "${4:-HEAD~1..HEAD}" > "$folder/out" 2>&1 || code=$?
  if [ $code = "$2" ] && grep -q "$3" "$folder/out" && ! grep -qi 'zebrafish\|two words' "$folder/out"; then echo "ok: $1"
  else echo "FAILED: $1 (exit code $code)"; failed=1; fi
}
printf 'one\ntwo\nhas zebraFISH in it\n' > a.txt; commit Change
expect 'a file' 1 'in a.txt, line 3 '
printf 'one\ntwo\n' > a.txt; commit Change
expect 'taking a word out' 0 'Checked 1 '
printf 'x\n' > 'my zebrafish.txt'; commit Change
expect 'a file name' 1 'name of changed file number 1 '
printf 'two  words\n++ b/two words\n' > b.txt; commit Change
expect 'a phrase' 1 'in b.txt, line 2 '
printf 'Z\000e\000b\000r\000a\000f\000i\000s\000h\000\n\000' > utf16.txt; commit Change
expect 'UTF-16' 1 'in utf16.txt'
commit 'About Zebrafish'
expect 'a message' 1 'the message or the author'
git config user.email zebrafish@example.com; commit Change; git config user.email tester@example.com
expect 'an email address' 1 'the message or the author'
printf 'nothing\n' > c.txt; commit Change
expect 'an ordinary commit' 0 'Checked 1 '
expect 'commits that are not there' 2 '' nowhere..HEAD
git checkout -q -b side; printf 'side\n' > d.txt; commit Side
git checkout -q main; printf 'main\n' > d.txt; commit Main
git merge -q side > /dev/null 2>&1 || true
printf 'zebrafish\n' > d.txt; commit Merge
expect 'a merge' 1 'in d.txt, line' 'HEAD^1..HEAD'
PRIVATE_WORDS=' '
expect 'no words' 2 'nothing to look for'
exit $failed
