#!/bin/zsh
# Add the claude-skills marketplace to Claude Code and install its plugins, or bring them up to date.
# Safe to run again: an existing marketplace is refreshed and installed plugins are updated in place.
#
# Usage:
#   scripts/bootstrap.sh                  # install or update every plugin in the marketplace
#   scripts/bootstrap.sh testing          # only the plugins you name
#
# Like claude itself, it respects CLAUDE_CONFIG_DIR.

emulate -L zsh
setopt err_exit no_unset pipe_fail

readonly REPO="akoooo27/claude-skills"
readonly MARKETPLACE="claude-skills"

die()  { print -u2 -r -- "bootstrap: error: $*"; exit 1; }
step() { print -r -- "==> $*"; }

# 1. Tools
for tool in claude gh git jq; do
  command -v "$tool" >/dev/null 2>&1 || die "'$tool' is not on PATH. See 'Set up a new Mac' in the README."
done

# 2. gh must be signed in
gh auth status --hostname github.com >/dev/null 2>&1 \
  || die "gh is not signed in to github.com. Run: gh auth login --hostname github.com --git-protocol https --web"

# 3. The private repo must be reachable, through the API and through git without a password prompt
#    (Claude Code clones with git and cannot answer a prompt; it tries SSH first, then HTTPS).
gh repo view "$REPO" --json name >/dev/null 2>&1 \
  || die "cannot reach github.com/$REPO as the account gh is signed in to. Check 'gh auth status' and your network."
if ! GIT_TERMINAL_PROMPT=0 git ls-remote --exit-code "https://github.com/$REPO.git" HEAD >/dev/null 2>&1 \
   && ! GIT_SSH_COMMAND="ssh -o BatchMode=yes -o ConnectTimeout=5" git ls-remote --exit-code "git@github.com:$REPO.git" HEAD >/dev/null 2>&1; then
  die "git cannot read $REPO without a password prompt. Run: gh auth setup-git"
fi

marketplace_location() {
  claude plugin marketplace list --json \
    | jq -r --arg m "$MARKETPLACE" '.[] | select(.name == $m) | .installLocation // empty'
}

# 4. Marketplace: add it, or refresh it if it is already there
if [[ -n "$(marketplace_location)" ]]; then
  step "Marketplace $MARKETPLACE is already added; refreshing it"
  claude plugin marketplace update "$MARKETPLACE"
else
  step "Adding marketplace $MARKETPLACE from $REPO"
  claude plugin marketplace add "$REPO"
fi

location="$(marketplace_location)"
catalog="$location/.claude-plugin/marketplace.json"
[[ -n "$location" && -f "$catalog" ]] || die "marketplace $MARKETPLACE was not added: no catalog found."

# 5. Plugins: install the ones that are missing, update the ones that are installed
available=(${(f)"$(jq -r '.plugins[].name' "$catalog")"})
if (( $# )); then wanted=("$@"); else wanted=("${available[@]}"); fi
for p in "${wanted[@]}"; do
  (( ${available[(Ie)$p]} )) || die "no plugin named '$p' in $MARKETPLACE. Available: ${available[*]}"
done

installed=(${(f)"$(claude plugin list --json \
  | jq -r --arg suffix "@$MARKETPLACE" '.[] | select(.scope == "user" and (.id | endswith($suffix))) | .id')"})

for p in "${wanted[@]}"; do
  id="$p@$MARKETPLACE"
  if (( ${installed[(Ie)$id]} )); then
    step "Updating $id"
    claude plugin update "$id" --scope user
  else
    step "Installing $id"
    claude plugin install "$id" --scope user
  fi
done

step "Done. Restart Claude Code and the Claude desktop app to load new or changed skills."
