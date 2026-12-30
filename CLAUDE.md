# Before every push

This repository is meant to be public, and what has been pushed can't be taken back. Scan the new commits first, and don't push if either finds something:

```
sh tools/checks/gitleaks.sh origin/main..HEAD
sh tools/checks/private-words.sh origin/main..HEAD
```

The second needs the private words in the `PRIVATE_WORDS` variable. If it isn't set, say so to the person you work for, and look through the commits yourself for real names, email addresses, user names, computer names and paths with a user name in them. Never write the private words in a file, a commit or a pull request here.
