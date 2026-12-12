# promptingguide.ai: techniques map

This is a local summary of https://www.promptingguide.ai (DAIR.AI) and is only a map. Fetch the live pages when you can, and fall back on this file when you can't. The summary was taken in December 2026. If the live index lists techniques that aren't here, read those pages too.

**Contents**
- [Foundations (apply to every prompt)](#foundations-apply-to-every-prompt)
- [Techniques you can write into a prompt](#techniques-you-can-write-into-a-prompt)
- [System-level techniques (prompt-level takeaway only)](#system-level-techniques-prompt-level-takeaway-only)

---

## Foundations (apply to every prompt)

### Elements of a prompt
https://www.promptingguide.ai/introduction/elements

A prompt is built from any of four elements, and not every prompt needs all four:
- **Instruction**: the specific task to perform, such as "Classify the text into neutral, negative, or positive."
- **Context**: external information or extra context that steers the response, examples included.
- **Input data**: the input or question to respond to.
- **Output indicator**: the type or format of the output, such as ending the prompt with "Sentiment:".

### General tips for designing prompts
https://www.promptingguide.ai/introduction/tips

1. **Start simple and iterate.** Add elements and context as needed, and break big tasks into subtasks rather than writing one giant instruction.
2. **The instruction.** Use command verbs (Write, Classify, Summarize, Translate, Order). Put the instruction at the start, and use a clear separator such as `###` between the instruction and the context or input.
3. **Specificity.** Be very specific and descriptive about the task and the desired output. No magic keywords exist, so clarity and structure are what matter. Examples help pin down the output format, as in "Desired format: Place: <comma_separated_list_of_places>". Keep details relevant, because unnecessary detail dilutes the prompt.
4. **Avoid imprecision.** Be direct and concrete. The vague "Keep the explanation short, only a few sentences, and don't be too descriptive" becomes "Use 2–3 sentences to explain the concept of prompt engineering to a high school student."
5. **Say what to do rather than what not to do.** The site shows an agent told "DO NOT ASK FOR INTERESTS. DO NOT ASK FOR PERSONAL INFORMATION" that asked anyway. The fix states the desired behavior: recommend from the top global trending movies, and if there is nothing to recommend, reply with a specific fallback sentence.

---

## Techniques you can write into a prompt

### Zero-shot prompting
https://www.promptingguide.ai/techniques/zeroshot
- **What it is**: a direct instruction with no examples, which relies on instruction tuning.
- **When to use it**: tasks the model already understands, such as standard classification, summarization or translation.
- **In a prompt**: state the task, the allowed labels or format, and an output indicator.
- **Limits**: when zero-shot falls short, add demonstrations (few-shot).

### Few-shot prompting
https://www.promptingguide.ai/techniques/fewshot
- **What it is**: demonstrations in the prompt that steer in-context learning.
- **When to use it**: an unusual format, style, tone or label set, or anything where showing beats describing.
- **In a prompt**: give one or more examples in one consistent format (input → output). Harder tasks may need 3, 5 or 10. The research the page cites found that the label space, the input distribution and the format of the examples all matter, and that consistent format matters even when the labels are imperfect.
- **Limits**: few-shot alone is unreliable for multi-step reasoning, so pair it with chain-of-thought.

### Chain-of-thought (CoT)
https://www.promptingguide.ai/techniques/cot
- **What it is**: intermediate reasoning steps before the answer.
- **When to use it**: arithmetic, logic, commonsense and symbolic reasoning, and any multi-step problem.
- **In a prompt**:
  - Few-shot CoT: the examples show their reasoning before the answer. One example can be enough.
  - Zero-shot CoT: add a step-by-step trigger. "Let's think step by step." is the classic. The APE page reports that "Let's work this out in a step by step way to be sure we have the right answer." did better.
- **Limits**: CoT is described as emergent in sufficiently large models, and auto-generated reasoning chains can contain mistakes.

### Meta prompting
https://www.promptingguide.ai/techniques/meta-prompting
- **What it is**: a prompt about the structure and syntax of a task, using abstract templates rather than content-specific examples.
- **When to use it**: reasoning, math and coding problems, and reusable prompt templates. It is token-efficient.
- **In a prompt**: give an abstract scaffold of labeled sections for the problem and the solution format, in place of worked examples.
- **Limits**: it assumes the model already knows the task. It is weaker on novel tasks, as zero-shot is.

### Self-consistency
https://www.promptingguide.ai/techniques/consistency
- **What it is**: sample several diverse chain-of-thought reasoning paths and keep the answer they most agree on.
- **When to use it**: arithmetic and commonsense reasoning where one reasoning path may go wrong.
- **In a prompt**: real sampling takes several calls. The closest single-prompt approximation is to have the model solve the problem independently more than one way, compare the answers, and report the consensus or flag the disagreement.
- **Limits**: the full method needs multiple samples and aggregation.

### Generate knowledge prompting
https://www.promptingguide.ai/techniques/knowledge
- **What it is**: generate the relevant knowledge first, then answer with that knowledge as context.
- **When to use it**: commonsense or domain questions where the model needs to surface facts before judging.
- **In a prompt**: two steps, "First, list the facts and considerations relevant to X" and then "Using those, answer…". The page's question-answer format is Question, then Knowledge, then "Explain and Answer".
- **Limits**: the quality of the answer, and the model's confidence, depend on the knowledge it generated.

### Prompt chaining
https://www.promptingguide.ai/techniques/prompt_chaining
- **What it is**: split a task into subtasks, and feed the output of one prompt into the next.
- **When to use it**: complex tasks that a single prompt handles poorly. Chaining also brings transparency, controllability and easier debugging.
- **In a prompt**: write a sequence of prompts, each stating what it receives. For example, prompt 1 extracts relevant quotes into `<quotes>`, and prompt 2 answers from the quotes. Within a single prompt, ask for labeled intermediate sections before the final output.
- **Limits**: each step can carry artifacts forward, so add a cleanup step if needed.

### Tree of thoughts (ToT)
https://www.promptingguide.ai/techniques/tot
- **What it is**: explore a tree of intermediate "thoughts" with self-evaluation, lookahead and backtracking.
- **When to use it**: tasks that need exploration or strategic planning, where several paths are plausible.
- **In a prompt**: the single-prompt version (Hulbert) is "Imagine three different experts are answering this question. All experts will write down 1 step of their thinking, then share it with the group…". More generally, generate several candidates, rate each one (sure / maybe / impossible), drop the weak ones and continue.
- **Limits**: the full method needs multiple calls and a search algorithm. The single-prompt version is a simplification.

### Retrieval augmented generation (RAG)
https://www.promptingguide.ai/techniques/rag
- **What it is**: retrieve relevant documents and add them to the prompt before generation.
- **When to use it**: knowledge-heavy tasks, facts that change, and reducing hallucination.
- **In a prompt**: provide or point to the source material, require answers drawn from it and cited, and specify what to do when the answer isn't in the sources.
- **Limits**: the model's built-in (parametric) knowledge is static, which is why RAG exists. The answer can only be as good as the sources retrieved.

### Program-aided language models (PAL)
https://www.promptingguide.ai/techniques/pal
- **What it is**: the model writes a program as its reasoning, and an interpreter computes the answer.
- **When to use it**: math, dates, aggregation, and anything that can be computed.
- **In a prompt**: have the model write and run code (Python, SQL) for the calculations instead of computing in prose. The page's examples put the question and reasoning in code comments, followed by code.

### ReAct
https://www.promptingguide.ai/techniques/react
- **What it is**: interleave reasoning traces with actions that query external sources or tools.
- **When to use it**: knowledge-heavy question answering, decision-making, and agents with tools.
- **In a prompt**: a Thought → Action → Observation loop. For agents, this means telling the model to investigate with its tools before concluding and to let each observation shape the next step. For tasks with many actions, reasoning can be sparse.
- **Limits**: ReAct is less flexible than free reasoning, and poor search results derail it. The page reports that the best results came from combining ReAct with CoT and self-consistency.

### Directional stimulus prompting
https://www.promptingguide.ai/techniques/dsp
- **What it is**: a separately trained policy model produces hints that steer a frozen model, for example toward the content of a summary.
- **In a prompt**: the trained part can't be reproduced by hand. The takeaway is to include explicit hint keywords or points the output must cover.

### Multimodal CoT
https://www.promptingguide.ai/techniques/multimodalcot
- **What it is**: two stages. First generate a rationale from the text and the image, then infer the answer from that rationale.
- **In a prompt**: when images are involved, ask the model to describe and reason about what the image shows before answering.

---

## System-level techniques (prompt-level takeaway only)

These are frameworks or research methods rather than things you write into one prompt. Use them only for the takeaway.

| Technique | URL | What it is | Prompt-level takeaway |
|---|---|---|---|
| Automatic Reasoning and Tool-use (ART) | /techniques/art | A frozen model picks reasoning and tool-use examples from a task library, pauses at tool calls, and folds the results in | Interleave reasoning steps with tool calls, and use each tool result before continuing |
| Automatic Prompt Engineer (APE) | /techniques/ape | A model generates candidate instructions, and the best is chosen by evaluation score | The step-by-step trigger it discovered, "Let's work this out in a step by step way to be sure we have the right answer.", worth using verbatim |
| Active-Prompt | /techniques/activeprompt | Finds the questions the model is most uncertain about and has humans annotate those as CoT examples | Choose examples from the cases the model gets inconsistent or wrong, not easy arbitrary ones |
| Reflexion | /techniques/reflexion | An actor, an evaluator and a self-reflection step, with verbal feedback stored as memory across attempts | On a retry or an iterative task, check the result against criteria, write down what went wrong, and use that on the next attempt. It depends on the model evaluating itself well |
| Graph prompting | /techniques/graph | A prompting framework for graph-structured tasks (GraphPrompt) | The page has no content yet, so nothing to apply |

All URLs are relative to https://www.promptingguide.ai.
