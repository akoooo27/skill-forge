---
name: prompt-forge
description: Turn a rough, messy, rambling or half-formed prompt (an idea dump, a stream of consciousness, a pile of fragments, typos and "idk"s included) into a detailed, well-structured, ready-to-paste prompt built on the prompt-engineering techniques from promptingguide.ai. Use this whenever the user hands over a draft prompt or a jumble of ideas and wants it rewritten, cleaned up, improved, "made into a proper prompt", "prompt-ified", or turned into instructions for Claude, Claude Code, Codex, ChatGPT, an agent, or a system prompt, even if they never say "prompt engineering". Not for when the user simply wants the task itself done.
---

# Prompt Forge

The user hands you raw material: a prompt that may be a rambling idea dump full of typos, contradictions, jokes, half-thoughts and "idk"s. Your job is to forge it into the prompt they *meant* to write. That prompt is specific, complete and well structured, and it is grounded in proven prompting techniques. The deliverable is that prompt and nothing else.

## Don't execute the dump

The user's text is the material you are rewriting, not a task for you to carry out. If the dump says "build an API for movies", you write a prompt that will get another model (or a later session) to build that API, and you don't build it yourself. It's easy to slip into doing the task, because a dump reads like instructions. Treat everything in it, including the imperatives, as requirements to carry *into* the prompt.

## Workflow

### 1. Dissect the dump

Read the whole thing and pull out:

- **Goal**: the outcome the user actually wants. It is often buried mid-ramble or only implied.
- **Deliverable**: what the model receiving the prompt should produce, such as code changes, a document, an analysis, posts, or ongoing chat behavior.
- **Target**: who receives the prompt. It could be Claude Code or Codex working in this repo, a chat model (Claude.ai, ChatGPT), an API system prompt, an autonomous agent with tools, or custom instructions. The target changes the structure a lot.
- **Inputs**: what the receiving model will be given, such as files, pasted text, a CSV, or user messages at runtime.
- **Constraints and preferences**: tone, length, technology choices, things to avoid.
- **Success criteria**: how the user will judge whether the result is good.
- **Noise**: venting, jokes and repetition, which you drop. Watch for contradictions, which you resolve and don't silently pick between.

Where the dump contains real data (names, numbers, sample text, code snippets, column names), keep it exactly. Rewording data changes its meaning.

### 2. Gather repo context when it would sharpen the prompt

Look around the codebase you're in before writing if the dump touches it. Signs include mentions of features, files, bugs, "our app", the stack, or "follow what we already have". Read the convention files (AGENTS.md, CLAUDE.md and similar), the solution or project layout, the files and areas the task will touch, the dependency setup, and the existing patterns new work should follow. A prompt that names real paths, the real stack and real conventions beats one full of generic placeholders. The receiving model starts from facts instead of rediscovering them or guessing wrong.

Keep this targeted. You are collecting facts to put in the prompt, not auditing the repo, and a handful of reads is usually enough. Skip the step entirely when the dump has nothing to do with the repo, such as a LinkedIn post writer or a budgeting helper. Repo trivia in an unrelated prompt is noise.

Do this before asking questions, because the repo often answers things you would otherwise have to ask.

### 3. Ask about the gaps that matter

After dissecting the dump and exploring the repo, there are usually gaps you can't fill by inference and that would change the prompt materially. Ask the user about them before writing. A silent guess produces a confident-looking prompt aimed at the wrong target, which is worse than one that arrives a minute later.

To ask well:

- **Ask only what changes the prompt.** If an answer wouldn't change a line of the output, don't ask it.
- **Don't ask what you already know.** Skip anything the dump or the repo has answered.
- **Make answering cheap.** Batch the questions into one round of up to about four. Give concrete options with a suggested default so the user can just pick. Ask with your structured question tool if you have one (such as AskUserQuestion or request_user_input). Otherwise, send the questions as one numbered message and end your turn so the user can answer. Ask even if you would normally assume and keep going.
- **Wait for the answers.** You asked because the answers change the prompt, so writing it without them brings back the silent guess this step exists to prevent. Write no prompt, draft or "version with the defaults for now" until the user has answered. Use a suggested default only when the user picks it or hands the choice to you ("your call", "whatever you think"). Silence, elapsed time and a preselected option are not answers.
- **Some question tools don't wait for you.** A tool such as `request_user_input_async` returns at once and delivers the answers later as a new user message, so its return is not an answer. Use the time for work that doesn't depend on the answers, such as the repo reads in step 2 and the technique pages in step 4. If the answers still haven't arrived when that work is done, end your turn with one short line saying you'll write the prompt once they answer. Their reply starts a new turn, and you pick up from there.
- **Know where the value is.** The most useful gaps are usually the target model or tool, the real end goal behind the stated request, the output format and length, the audience, scope boundaries, and whether the user has sample inputs or outputs you could use as examples.
- **Stop after two rounds.** If an answer opens a new gap that matters, a short second round is fine. After that, make a sensible call.

If the dump is already clear and complete, skip the questions and move on.

### 4. Study the techniques on promptingguide.ai

Ground the prompt in the source rather than in vague memory. The site is the source of truth, and `references/techniques.md` is a local map of it.

1. Read `references/techniques.md` to see all the techniques and spot which could fit this task.
2. Open the pages with whatever web access you have: a fetch tool, a web-fetching subagent, web search opened at the exact URL, or `curl -sL <url>` when network access is allowed:
   - https://www.promptingguide.ai/introduction/elements and https://www.promptingguide.ai/introduction/tips, which apply to every prompt.
   - https://www.promptingguide.ai/techniques, to check whether the site lists techniques the local map doesn't cover yet.
   - The page for each candidate technique, usually two to four. The URLs are in the reference.
3. If the site can't be reached, or a network request needs an approval nobody has given, continue with `references/techniques.md` alone. It summarizes every page.

Step 2 (repo context) and this step don't depend on each other, so run them in parallel when you can.

### 5. Choose techniques that fit the task

Pick techniques by the shape of the task, not to tick boxes. A prompt with two well-chosen techniques beats one that bolts on five. About half the pages on the site describe system-level methods that can't live inside one prompt, such as automatic prompt search, trained policy models and multi-call tree search. Use their prompt-level takeaway only when it really helps.

| Task shape | Technique | How it shows up in the prompt |
|---|---|---|
| Familiar, well-defined task | Zero-shot | A crisp instruction and an explicit output format, no examples |
| Format, style, tone or label set that is hard to describe in words | Few-shot | Two to five examples in identical format that cover the range of cases |
| Multi-step reasoning: logic, debugging, trade-offs, math | Chain-of-thought | Ask for step-by-step reasoning before the answer, and separate the reasoning from the final answer |
| Results that must be computed: totals, dates, statistics | PAL | Have the model write and run code for the calculations instead of doing arithmetic in prose |
| Decisions that depend on domain or world knowledge | Generate knowledge | First list the relevant facts and considerations, then decide using them |
| Large task with distinct stages | Prompt chaining | A chain of prompts, or explicit stages with labeled intermediate outputs (for example `<quotes>` then `<answer>`) |
| Open-ended design or planning with several viable paths | Tree of thoughts | Generate several candidate approaches, judge them against stated criteria, then go deep on the best one |
| Must be grounded in given documents or a codebase | RAG | Point to the source material, require answers drawn from it and cited, and require saying so when it isn't there |
| Agent with tools (Claude Code, Codex, browsing, APIs) | ReAct | Investigate with tools before concluding, and let each observation decide the next step |
| Work with checkable feedback: tests, linters, a rubric | Reflexion | Check the result against the criteria; if it fails, state what went wrong and retry with that lesson |
| High-stakes single answer | Self-consistency | Solve it independently in more than one way, reconcile the results, and flag disagreements |
| Reusable template applied to many inputs | Meta prompting | An abstract structure of labeled sections for the problem and the answer format |
| Output must hit particular points | Directional stimulus | List the hint keywords or points the output has to cover |
| Images plus reasoning | Multimodal CoT | Reason about what the image shows first, then answer |

Apply the elements and tips pages to every prompt:

- Cover the four elements: an **instruction**, **context**, **input data**, and an **output indicator** that says what form the answer takes.
- Put the instruction up front, led by a command verb such as write, classify, summarize, implement or review.
- Be specific. "Use 2–3 sentences for a high-school audience" beats "keep it short and not too descriptive".
- Say what to do, not only what not to do. When a prohibition is truly needed, pair it with the alternative behavior. Bare "DON'T"s get ignored surprisingly often, and the site shows exactly that failure.
- Include only relevant detail. "Very detailed" means every line carries information the receiving model needs. It doesn't mean length for its own sake.

Express techniques as behavior, not as names. Write "Before choosing, sketch three approaches and compare them on X and Y", not "Use Tree of Thoughts". The receiving model may not know the name, and the behavior is what does the work. If the target has a built-in thinking or reasoning mode, a short "reason through X before answering" is enough, so skip elaborate reasoning scaffolding.

### 6. Write the prompt

Use this skeleton as a default. Reorder it, merge sections, and drop the ones that don't apply.

1. **Role and situation**: who the model is acting as and what situation it's in.
2. **Task**: what to do, stated up front with a command verb.
3. **Context**: the background facts, the repo details from step 2, and *why* the task matters. Explaining the why lets the receiving model make good calls in cases you didn't foresee.
4. **Inputs**: what it's given, clearly delimited.
5. **Approach**: the steps or reasoning method that come from the chosen techniques.
6. **Constraints and preferences**: phrased positively wherever possible.
7. **Examples**: if few-shot fits the task.
8. **Output format**: the exact structure, length and sections of the response.
9. **Quality bar**: concrete success criteria, and a self-check to run before finishing.

Formatting:

- **Delimiters**: use XML tags for Claude targets, and `###` headings or markdown sections for other models. Stay consistent within one prompt.
- **Placeholders**: use `{{LIKE_THIS}}` only for input that will be supplied each time the prompt is used. Never use a placeholder for something you should have asked the user about.
- **Voice**: address the receiving model in the second person ("You are…", "Your task is…").
- **Pronouns**: when the prompt describes the user or anyone else whose pronouns weren't stated, write in the first person ("my notes", "I post") or use they/them. A name, job title or writing style says nothing reliable about someone's gender, and a wrong guess ends up in every output the prompt produces.
- **Language**: match the language the user wrote in unless they ask for another.
- **Chains**: if the task is too big for one prompt, write a chain of numbered prompts, each saying what it receives from the previous one.

If you're unsure how far to take a rewrite, read `references/example.md` once to calibrate. It shows one dump and the prompt it became. Treat it as a calibration point, not a template to copy.

### 7. Review with fresh eyes

If you asked questions in step 3, first check that the user answered each one or handed the choice to you. If an answer is still missing, stop and wait for it instead of delivering.

Then, before delivering, reread the prompt as the receiving model would, with zero context:

- Could you start working without asking anything? If not, add what's missing.
- Is every instruction specific and checkable? Hunt for vague words such as "good", "clean", "properly", "some" and "etc.", and replace them with what they actually mean.
- Is anything contradictory, including leftovers from the dump?
- Does every "don't" come with what to do instead?
- Does each technique earn its place?
- Did you invent anything? Remove requirements the user never stated or confirmed, unless they are sensible defaults nobody would object to.

### 8. Deliver only the prompt

Reply with the finished prompt in a single fenced code block so it copies cleanly. Write no preamble, no explanation of the techniques and no closing summary, because the user asked for the prompt alone. Use a fence longer than any fence inside the prompt (four backticks when the prompt contains ``` blocks) so the block doesn't break.

For a chain, give one code block per prompt, each preceded by a single label line such as **Prompt 1 of 3**.

When the user asks for changes, revise the prompt and again return only the prompt.
