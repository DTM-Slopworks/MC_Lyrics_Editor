#!/bin/sh
# Looks for private words (real names, addresses, computer names...) in commits: private-words.sh origin/main..HEAD
# It checks added lines, file names, messages, and the names and email addresses on the commits. Not pictures.
# The words come from the PRIVATE_WORDS variable, one word or phrase per line. Capitals don't matter.
# They are never in this repository, and are never printed: only where they are.
# Exits with 1 if it finds a word, and with 2 if it couldn't check.
set -u
export LC_ALL=C

WORDS=$(printf '%s\n' "${PRIVATE_WORDS:-}" | tr -d '\r' | sed -e 's/^[[:space:]]*//' -e 's/[[:space:]]*$//' -e '/^$/d')
unset PRIVATE_WORDS
if [ -z "$WORDS" ]; then echo "PRIVATE_WORDS is empty, so there is nothing to look for." >&2; exit 2; fi
export WORDS

matcher='
  BEGIN { words = split(tolower(ENVIRON["WORDS"]), word, "\n"); where = ENVIRON["WHERE"] }
  function has(text,  i) { text = tolower(text); for (i = 1; i <= words; i++) if (index(text, word[i])) return 1; return 0 }'

# Without the NULs, UTF-16 text can be searched too
check_diff() {
  tr -d '\000' | WHERE="$1" awk "$matcher"'
    function count(part) { return part ~ /,/ ? substr(part, index(part, ",") + 1) + 0 : 1 }
    old > 0 || new > 0 {
      if (/^\+/) { if (has(substr($0, 2))) { print "Private word in " name ", line " line " (" where ")"; found = 1 } line++; new-- }
      else if (/^-/) old--
      next
    }
    /^diff --git / {
      name = "changed file number " (++files); hidden = has($0)
      if (hidden) { print "Private word in the name of " name " (" where ")"; found = 1 }
    }
    /^\+\+\+ / && !hidden { name = substr($0, 5); sub(/^"?b\//, "", name); sub(/"?\t?$/, "", name) }
    /^@@ / { old = count($2); new = count($3); line = substr($3, 2) + 0 }
    END { exit found }'
}

check_text() {
  WHERE="$1" awk "$matcher"'
    has($0) { found = 1 }
    END { if (found) print "Private word in the message or the author of " where; exit found }'
}

bad=0
total=0
diff=$(mktemp) || exit 2
trap 'rm -f "${diff:?}"' EXIT
commits=$(git rev-list "$1") || exit 2
for commit in $commits; do
  total=$((total + 1))
  where="commit $(git rev-parse --short "$commit")"
  git show -s --format='%an%n%ae%n%cn%n%ce%n%B' "$commit" | check_text "$where" || bad=1
  # Of a merge, only what the merge itself changed: the commits it brings in are checked on their own
  git -c core.quotePath=false show --format= --diff-merges=remerge --no-color --no-ext-diff --no-textconv \
    --no-renames --text --unified=0 --src-prefix=a/ --dst-prefix=b/ "$commit" > "$diff" || exit 2
  check_diff "$where" < "$diff" || bad=1
done
echo "Checked $total commits for private words."
exit $bad
