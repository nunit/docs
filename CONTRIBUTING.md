# Contributing to the NUnit Documentation

We're glad you're interested in helping with the NUnit documentation! This guide is a brief intro to the project and some suggestions.

Rule number 1: When in doubt, reach out! There's no harm in opening an issue to have a discussion.

## Who can contribute

Anyone can contribute! And we really want new contributors, so join in!

We'd love to know who you are, so please indulge us by making your GitHub profile a little informative.

Many people have "funny" account names, which is absolutely fine. But if you do, please add a name that tells us a little more about you. It doesn't have to be your full name, just something that helps us know who we're talking to.

Next is your location or time zone. This helps us know when you're likely to be active, and often gives us a clue about which language you speak. All of this makes it easier for us to communicate with you.

Contributors come with very different backgrounds. Some have been on GitHub for years, while others are just getting started.

If you've been around for a while, your GitHub profile already tells us quite a lot. We'll often have a look and quickly get an idea of what kind of developer you are—frontend, backend, testing, QA, or perhaps even a CEO who's tired of CEO-ing and wants to do some real work between meetings!

If you're new to GitHub, we'd really appreciate a little more information, either in your profile or in your first comment. A short introduction goes a long way. If you're a student, tell us! If you're experimenting with open source or just looking for something interesting to work on, tell us that too. If you're an experienced developer but this is your first time on GitHub, we'd love to know. It helps us meet you where you are and provide the right kind of guidance.

Finally, if you work for a company—and especially if you're contributing because of your company's needs—it's useful to mention that in your profile or introduction as well.

A good profile helps build trust.

Here are a few examples of good GitHub profiles (including some of the NUnit maintainers). They're all different, but hopefully they give you the general idea.

- [Manfred](https://github.com/manfred-brands)
- [Terje](https://github.com/osiristerje)
- [Steven](https://github.com/stevenaw)

PS: *We will never discriminate against anyone based on who you are or why you want to contribute.*

## Use of AI and Prevention of AI Slop

AI is here to stay, and yes, we know you'll use it — we do too. The important part is **how** you use it. AI is a powerful tool when used wisely, and it can make you both more productive and a better contributor.

> [!IMPORTANT]
> We don't accept [AI Slop](https://arxiv.org/html/2603.27249v1): large amounts of AI-generated content that has not been properly reviewed, understood, or validated by the contributor.
>
> Contributions generated and submitted entirely by AI agents, without meaningful human review and ownership, are not accepted.
>
> We don't accept pull requests from accounts that run AI agents to send changes to many unrelated projects across GitHub, even when the AI use is disclosed. Every pull request takes maintainer time to review, check and approve. Such pull requests are closed, and the account may be blocked from the NUnit organization. This doesn't apply to contributors who use AI in their own work and review and own their changes as described above, also when that work spans several NUnit repositories.
>
> **You are responsible for everything you submit**, regardless of whether it was written by you or generated with the help of AI.  Please don't create unnecessary work for the maintainers by submitting content that hasn't been properly reviewed, understood, or tested.
>
> Repeated violations may result in you being blocked from contributing.

### These are easy wins

- Use AI to improve spelling, grammar, and sentence structure.
- Use AI to analyze existing code and explain how it works.
- Use AI to help you understand an issue or come up with a plan before you start coding.
- Use AI to review your own work before submitting it.

### But be more careful with coding and documentation

- Use AI to write code, but keep the context small and generate small, focused changes. **You** should know what you want to achieve and **you** should drive the AI—not the other way around.
- Use AI to write unit tests, but keep in mind that you must explicitly steer it to test the **problem**, not just verify the fix it suggested.
- Use AI to help write documentation, but always read it carefully yourself and verify that it is actually correct.
- Treat AI-generated code as a first draft. Review it just as carefully as you would review code from another contributor.
- Don't submit code that you can't explain, debug, or maintain yourself.
- Avoid large AI-generated rewrites or broad refactorings unless they've first been discussed with a maintainer.
- AI can confidently provide incorrect explanations. Always verify technical details before including them in code comments, documentation, issues, or pull requests.

### AI works best when you stay in control

The best AI-assisted contributions are usually those where the contributor already understands the problem and uses AI to speed up the work—not to replace their own thinking.

**Think of AI as an assistant, not as the contributor.** It can help you work faster, but it should never replace your understanding, judgment, or responsibility.

Small, well-understood, carefully reviewed contributions are almost always better than large AI-generated ones.

Remember that maintainer time is one of the project's most valuable resources. Please help us spend it improving NUnit rather than reviewing AI-generated mistakes.

### Further reading

- LLVM's excellent
  [AI Tool Use Policy](https://llvm.org/docs/AIToolPolicy.html),
  which follows many of the same principles as ours.


## How to Submit an Issue

Please submit a docs issue on our GitHub issues page at <https://github.com/nunit/docs/issues/new>.

We'll do our best to work with you and help you, whatever the issue is. For the best possible results:

* Try to make your issue as specific as possible
* Tell us what your expectation was of what *should* happen, as well as what *actually* happened. Lots of issues can be resolved by understanding someone's expectations.

## Have an Idea / Request for Improvement?

That's great! We love to hear feedback on how we can improve things.

Please know, however, that we may not be able to immediately implement your ideas or suggestions. OSS work is sometimes limited by time and other constraints.

We suggest [submitting an issue](https://github.com/nunit/docs/issues/new) with the idea or improvement so that we can discuss it first. At that point, assuming we agree it's a good fit, we will attempt to implement it, or guide you to help you do so within your own pull request(s).

## Contributing Code via a Pull Request

So you've got some docs you'd like to contribute to the project. First off -- **Thank you**! It means a lot to us that you'd take your time to help improve this project.

We try to avoid being strict about accepting PRs because we value contributions from others, but some general guidelines are below. If you are unsure about any of the steps to contribute, just ask -- we're happy to help.

## General Suggestions

* You should probably [submit an issue](https://github.com/nunit/docs/issues/new) before beginning a pull request. This makes sure that we have a good heads up that you want to contribute, and also makes sure that if we don't think the idea is a good fit, you don't spend time writing docs only to have the PR rejected later.
* We suggest creating a pull request early in the process and placing `WIP` or `In Progress` in the title of the pull request (you can edit it later). This way, as you add changes, we can see the progress, and might be able to jump in to help if we see things going off the rails. This one's your call, though; do whatever suits you.
* Try to make many small commits, with notes, at each step of the way. This will help us understand your thought process when we review the PR. We'll squash these changes at the end of the process, so no worries about being verbose throughout.
* Similarly, don't worry about pre-squashing your changes for us. We'll use Github's functionality at the end of the PR to do that when accepting it.
* Before asking for a review or declaring the PR to be ready, make sure the CI build passes. You'll receive updates on this as you go, so the status at any given time should hopefully be clear.

## How to Contribute

There are a few ways to contribute. Here's a video showing them, as of January 2023:

[![IMAGE ALT TEXT HERE](https://img.youtube.com/vi/VSJwystllJM/0.jpg)](https://www.youtube.com/watch?v=VSJwystllJM)

### Option 1: Using GitHub In-line Editing

* From the NUnit docs site, you can click `Improve This Document` to take you to the markdown file for the page you're viewing.
* From there, you can click the edit icon to edit the text.
* Once you've made your changes, you can click `Commit These Changes` which will guide you through creating a branch and pull request to submit the change to us.

Once the PR is submitted, our build will run. If there are any spellcheck issues or markdown linting issues, you'll receive an e-mail with the failures. No worries -- we'll help you out.

When the build succeeds, a bot will comment on your PR with a **preview link** to a temporary copy of the docs site that includes your changes, so you (and reviewers) can see exactly how they'll look. The preview updates with each push and is removed when the PR is closed. (Curious how it works? See [.github/PR-PREVIEWS.md](.github/PR-PREVIEWS.md).)

### Option 2: Fork & Commit as Typical

If you're familiar with OSS and GitHub, you can fork the repository, check it out, make a branch, and submit any changes. Our build process will pick up if there are spelling or markdown issues and we can work together to address them in the PR.

### Option 3: A Richer Experience with GitHub Codespaces

You can open the repository in GitHub Codespaces. This will open an instance of VS Code, in a browser window, with all of the extensions we use installed. You'll get:

* Syntax highlighting for spelling and markdown issues
* Auto-formatting on save according to our standards
* Simple command aliases in the terminal to cover most folks' workflows:
  * `spellcheck`: Check for spelling errors in docs
  * `lint`: Markdown linting
  * `build`: Use docfx to build site
  * `serve`: Build with docfx but also serve the generated site
  * `apidocs`: If needed, downloads the latest NUnit release to extract it to the right place so that the API documentation can generate. (This happens automatically upon startup)
  * `snippets`: Builds the snippets projects to ensure they work.

### Option 3a: A Container Within VS Code

You can check out the codebase on your local machine and open it with VSCode. If you have Docker installed, VS Code will prompt you to reopen within a container. It will build the same container that Codespaces above uses, and you'll have the same functionality available to you.

## Is this confusing? Do you need help? Do you feel hesitant?

That's a common feeling, especially if you're new to open source or making contributions. If you haven't heard a term like "pull request" before, don't worry -- we've got you covered. Let us know if you'd like to take a pass at making a change, and we'll help you along the way.

## How to build this Project

See the documentation in the [README.md](README.md) file.
