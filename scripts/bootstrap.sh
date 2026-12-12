#!/bin/zsh
# Set up the skill-forge marketplace on this Mac in Claude Code and Codex (each one that is installed),
# and install or update its plugins. Safe to run again: existing setups are refreshed in place.
#
# Usage:
#   scripts/bootstrap.sh                          # once per Mac: add or refresh the marketplace in both tools;
#                                                 #   Codex also installs or updates every plugin (Codex installs per user)
#   scripts/bootstrap.sh --repo                   # Claude Code: install/update every plugin in the git repo you are in
#   scripts/bootstrap.sh --repo testing           # ... or only the plugins you name
#   scripts/bootstrap.sh --repo --local testing   # ... only for you: .claude/settings.local.json, not committed
#   scripts/bootstrap.sh --update-all             # refresh both tools and update every installed plugin
#
# Claude Code installs plugins per repo: without --local they are enabled in the repo's .claude/settings.json,
# which you commit. Codex installs them once per user. Respects CLAUDE_CONFIG_DIR and CODEX_HOME.

emulate -L zsh
setopt err_exit no_unset pipe_fail

readonly REPO="akoooo27/skill-forge"
readonly MARKETPLACE="skill-forge"
readonly SCRIPT="$0"   # inside a function, zsh sets $0 to the function's name

die()  { print -u2 -r -- "bootstrap: error: $*"; exit 1; }
step() { print -r -- "==> $*"; }

# 0. Arguments
in_repo=false; update_all=false; scope=project; wanted=()
while (( $# )); do
  case "$1" in
    --repo)    in_repo=true ;;
    --local)   scope=local ;;
    --update-all) update_all=true ;;
    -h|--help) sed -n '2,14p' "$0" | sed 's/^# \{0,1\}//'; exit 0 ;;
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

# 1. Tools: gh, git and jq always; claude and codex when installed (at least one of them)
for tool in gh git jq; do
  command -v "$tool" >/dev/null 2>&1 || die "'$tool' is not on PATH. See the Quick start in the README."
done
has_claude=false; has_codex=false
command -v claude >/dev/null 2>&1 && has_claude=true
command -v codex  >/dev/null 2>&1 && has_codex=true
$has_claude || $has_codex || die "neither 'claude' nor 'codex' is on PATH. Install Claude Code or Codex first."
if $in_repo && ! $has_claude; then
  die "--repo installs Claude Code plugins in a repo, and 'claude' is not on PATH."
fi

# 2. The repo to install into (checked early, before anything changes)
if $in_repo; then
  root="$(git rev-parse --show-toplevel 2>/dev/null)" || die "--repo must be run from inside a git repository."
  cd "$root"; root="$(pwd -P)"
fi

# 3. gh must be signed in
gh auth status --hostname github.com >/dev/null 2>&1 \
  || die "gh is not signed in to github.com. Run: gh auth login --hostname github.com --git-protocol https --web"

# 4. The private repo must be reachable, through the API and through git without a password prompt
#    (both tools clone with git and cannot answer a prompt).
gh repo view "$REPO" --json name >/dev/null 2>&1 \
  || die "cannot reach github.com/$REPO as the account gh is signed in to. Check 'gh auth status' and your network."
if ! GIT_TERMINAL_PROMPT=0 git ls-remote --exit-code "https://github.com/$REPO.git" HEAD >/dev/null 2>&1 \
   && ! GIT_SSH_COMMAND="ssh -o BatchMode=yes -o ConnectTimeout=5" git ls-remote --exit-code "git@github.com:$REPO.git" HEAD >/dev/null 2>&1; then
  die "git cannot read $REPO without a password prompt. Run: gh auth setup-git"
fi

# 5. Claude Code
claude_marketplace_location() {
  claude plugin marketplace list --json \
    | jq -r --arg m "$MARKETPLACE" '.[] | select(.name == $m) | .installLocation // empty'
}

claude_setup() {
  if [[ -n "$(claude_marketplace_location)" ]]; then
    step "Claude Code: marketplace $MARKETPLACE is already added; refreshing it"
    claude plugin marketplace update "$MARKETPLACE"
  else
    step "Claude Code: adding marketplace $MARKETPLACE from $REPO"
    claude plugin marketplace add "$REPO"
  fi

  local location catalog
  location="$(claude_marketplace_location)"
  catalog="$location/.claude-plugin/marketplace.json"
  [[ -n "$location" && -f "$catalog" ]] || die "Claude Code: marketplace $MARKETPLACE was not added: no catalog found."

  if $update_all; then
    # Each repo keeps its own install, and 'claude plugin update' only updates the one for the repo it runs in.
    local -a entries
    entries=(${(f)"$(claude plugin list --json \
      | jq -r --arg suffix "@$MARKETPLACE" \
          '.[] | select(.id | endswith($suffix)) | [.scope, (.projectPath // "-"), .id] | @tsv')"})
    if (( ${#entries} == 0 )); then
      step "Claude Code: no plugins from $MARKETPLACE are installed in any repo yet."
      return 0
    fi
    local failed=0 entry s dir id
    for entry in "${entries[@]}"; do
      IFS=$'\t' read -r s dir id <<< "$entry"
      if [[ $dir == - ]]; then
        step "Claude Code: updating $id ($s scope)"
        claude plugin update "$id" --scope "$s" || failed=1
      elif [[ -d $dir ]]; then
        step "Claude Code: updating $id in $dir ($s scope)"
        (cd "$dir" && claude plugin update "$id" --scope "$s") || failed=1
      else
        step "Claude Code: skipping $id: $dir no longer exists (remove it with: claude plugin uninstall $id --scope $s, run from that path)"
      fi
    done
    (( failed == 0 )) || die "Claude Code: some updates failed; see the messages above."
    step "Claude Code: done. Restart Claude Code to load the changes."
    return 0
  fi

  if ! $in_repo; then
    step "Claude Code: done. To use the skills in a repo, cd into it and run: $SCRIPT --repo"
    return 0
  fi

  # Plugins in this repo: install the ones that are missing, update the ones that are installed
  local -a available installed
  available=(${(f)"$(jq -r '.plugins[].name' "$catalog")"})
  (( ${#wanted} )) || wanted=("${available[@]}")
  local p
  for p in "${wanted[@]}"; do
    (( ${available[(Ie)$p]} )) || die "no plugin named '$p' in $MARKETPLACE. Available: ${available[*]}"
  done

  installed=(${(f)"$(claude plugin list --json \
    | jq -r --arg suffix "@$MARKETPLACE" --arg scope "$scope" --arg root "$root" \
        '.[] | select(.scope == $scope and .projectPath == $root and (.id | endswith($suffix))) | .id')"})

  for p in "${wanted[@]}"; do
    id="$p@$MARKETPLACE"
    if (( ${installed[(Ie)$id]} )); then
      step "Claude Code: updating $id in $root ($scope scope)"
      claude plugin update "$id" --scope "$scope"
    else
      step "Claude Code: installing $id in $root ($scope scope)"
      claude plugin install "$id" --scope "$scope"
    fi
  done

  if [[ $scope == project ]]; then
    step "Claude Code: done. Commit .claude/settings.json in $root, then restart Claude Code in this repo."
  else
    step "Claude Code: done. Restart Claude Code in this repo."
  fi
}

# 6. Codex: plugins are installed once per user, so every plugin is installed or updated here
codex_setup() {
  if codex plugin marketplace list --json \
      | jq -e --arg m "$MARKETPLACE" '.marketplaces[] | select(.name == $m)' >/dev/null; then
    step "Codex: marketplace $MARKETPLACE is already added; refreshing it"
    codex plugin marketplace upgrade "$MARKETPLACE"
  else
    step "Codex: adding marketplace $MARKETPLACE from $REPO"
    codex plugin marketplace add "$REPO"
  fi

  local -a plugins
  plugins=(${(f)"$(codex plugin list --marketplace "$MARKETPLACE" --json --available \
    | jq -r '(.installed + (.available // []))[] | .name')"})
  (( ${#plugins} )) || die "Codex: marketplace $MARKETPLACE lists no plugins."
  local p
  for p in "${plugins[@]}"; do
    step "Codex: installing or updating $p@$MARKETPLACE"
    codex plugin add "$p@$MARKETPLACE"
  done
  step "Codex: done. Restart Codex to load the changes."
}

$has_claude && claude_setup
if $has_codex && ! $in_repo; then codex_setup; fi
$has_claude || step "Claude Code is not installed; skipped it."
$has_codex  || step "Codex is not installed; skipped it."
exit 0
