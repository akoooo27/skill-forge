#!/bin/zsh
# Set up the claude-skills marketplace on this Mac, and install or update its plugins in a repo.
# Safe to run again: an existing marketplace is refreshed and installed plugins are updated in place.
#
# Usage:
#   scripts/bootstrap.sh                          # once per Mac: check gh and git, add or refresh the marketplace
#   scripts/bootstrap.sh --repo                   # also install/update every plugin in the git repo you are in
#   scripts/bootstrap.sh --repo testing           # ... or only the plugins you name
#   scripts/bootstrap.sh --repo --local testing   # ... only for you: .claude/settings.local.json, not committed
#   scripts/bootstrap.sh --update-all             # refresh the marketplace and update the plugins in every repo
#
# Without --local, plugins are installed at project scope: enabled in the repo's .claude/settings.json,
# which you commit. Like claude itself, the script respects CLAUDE_CONFIG_DIR.

emulate -L zsh
setopt err_exit no_unset pipe_fail

readonly REPO="akoooo27/claude-skills"
readonly MARKETPLACE="claude-skills"

die()  { print -u2 -r -- "bootstrap: error: $*"; exit 1; }
step() { print -r -- "==> $*"; }

# 0. Arguments
in_repo=false; update_all=false; scope=project; wanted=()
while (( $# )); do
  case "$1" in
    --repo)    in_repo=true ;;
    --local)   scope=local ;;
    --update-all) update_all=true ;;
    -h|--help) sed -n '2,13p' "$0" | sed 's/^# \{0,1\}//'; exit 0 ;;
    -*)        die "unknown option '$1'. See --help." ;;
    *)         wanted+=("$1") ;;
  esac
  shift
done
if ! $in_repo && { (( ${#wanted} )) || [[ $scope == local ]]; }; then
  die "plugin names and --local need --repo. Run it from inside the repo, for example: bootstrap.sh --repo ${wanted[*]:-testing}"
fi
if $update_all && $in_repo; then
  die "use --update-all on its own: it updates every repo that has these plugins."
fi

# 1. Tools
for tool in claude gh git jq; do
  command -v "$tool" >/dev/null 2>&1 || die "'$tool' is not on PATH. See 'Set up a new Mac' in the README."
done

# 2. The repo to install into (checked early, before anything changes)
if $in_repo; then
  root="$(git rev-parse --show-toplevel 2>/dev/null)" || die "--repo must be run from inside a git repository."
  cd "$root"; root="$(pwd -P)"
fi

# 3. gh must be signed in
gh auth status --hostname github.com >/dev/null 2>&1 \
  || die "gh is not signed in to github.com. Run: gh auth login --hostname github.com --git-protocol https --web"

# 4. The private repo must be reachable, through the API and through git without a password prompt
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

# 5. Marketplace: add it, or refresh it if it is already there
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

if $update_all; then
  # Each repo keeps its own install, and 'claude plugin update' only updates the one for the repo it runs in.
  entries=(${(f)"$(claude plugin list --json \
    | jq -r --arg suffix "@$MARKETPLACE" \
        '.[] | select(.id | endswith($suffix)) | [.scope, (.projectPath // "-"), .id] | @tsv')"})
  (( ${#entries} )) || { step "No plugins from $MARKETPLACE are installed in any repo yet."; exit 0; }
  failed=0
  for entry in "${entries[@]}"; do
    IFS=$'\t' read -r s dir id <<< "$entry"
    if [[ $dir == - ]]; then
      step "Updating $id ($s scope)"
      claude plugin update "$id" --scope "$s" || failed=1
    elif [[ -d $dir ]]; then
      step "Updating $id in $dir ($s scope)"
      (cd "$dir" && claude plugin update "$id" --scope "$s") || failed=1
    else
      step "Skipping $id: $dir no longer exists (remove it with: claude plugin uninstall $id --scope $s, run from that path)"
    fi
  done
  (( failed == 0 )) || die "some updates failed; see the messages above."
  step "Done. Restart Claude Code to load the changes."
  exit 0
fi

if ! $in_repo; then
  step "Done. To use the skills in a repo, cd into it and run: $0 --repo"
  exit 0
fi

# 6. Plugins in this repo: install the ones that are missing, update the ones that are installed
available=(${(f)"$(jq -r '.plugins[].name' "$catalog")"})
(( ${#wanted} )) || wanted=("${available[@]}")
for p in "${wanted[@]}"; do
  (( ${available[(Ie)$p]} )) || die "no plugin named '$p' in $MARKETPLACE. Available: ${available[*]}"
done

installed=(${(f)"$(claude plugin list --json \
  | jq -r --arg suffix "@$MARKETPLACE" --arg scope "$scope" --arg root "$root" \
      '.[] | select(.scope == $scope and .projectPath == $root and (.id | endswith($suffix))) | .id')"})

for p in "${wanted[@]}"; do
  id="$p@$MARKETPLACE"
  if (( ${installed[(Ie)$id]} )); then
    step "Updating $id in $root ($scope scope)"
    claude plugin update "$id" --scope "$scope"
  else
    step "Installing $id in $root ($scope scope)"
    claude plugin install "$id" --scope "$scope"
  fi
done

if [[ $scope == project ]]; then
  step "Done. Commit .claude/settings.json in $root, then restart Claude Code in this repo."
else
  step "Done. Restart Claude Code in this repo."
fi
