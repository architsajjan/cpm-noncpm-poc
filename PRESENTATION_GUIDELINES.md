# Modernizing Enterprise .NET Applications with Central Package Management
## Presentation Transcript - Enterprise Ready

**Presenter:** Archit Sajjan  
**Audience:** Engineering Leadership, Product Development Directors, Senior Engineers  
**Duration:** 30-40 minutes

---

## SLIDE 1: Title Slide

**Good morning, everyone.**

Today, we're going to talk about something that many enterprises fear, many postpone, but all eventually must do: **modernizing legacy dependency management**.

This is the story of taking a massive, legacy, multi-solution .NET system—full of outdated patterns, package vulnerabilities, and inconsistencies—and transforming it into a stable, governable environment using **Central Package Management**, or **CPM**.

**By the end of this session, you will:**
- Understand why CPM is essential for enterprise .NET solutions
- Know exactly how to adopt it in your codebase
- Learn from real mistakes to avoid during migration
- See measurable business impact that will justify the investment

Let's begin.

---

## SLIDE 2: Agenda

**Here's what we'll cover today:**

First, we'll establish the problem context—the challenges that unite us here today. We'll explore this through **two real-world case studies** from actual enterprise migrations.

Then, we'll dive into **what CPM is** and why it's the robust solution to these problems. We'll see technical details: how to enable CPM, how it manages packages centrally, and how it prevents version drift.

We'll also briefly explore **multi-repo architectures** and what equivalents exist for our Java and Node.js team members.

Finally, I'll share **resources and lessons learned** from our actual migration journey—the tools, the pitfalls, and the wins.

**Let's start with the problem.**

---

## SLIDE 3: The Challenge - Why Are We Here?

**Here's the reality:** The bigger your monorepo, the more dependencies you manage. And managing them becomes exponentially more challenging over time.

Think about it:
- **Single repository codebases** with multiple solutions
- **Hundreds of projects** across those solutions
- **Post-build events** pushing DLLs to common locations
- **Dependent projects** pulling from those locations

This complexity doesn't get better on its own. It requires intentional modernization.

**The question is: How do we transform this chaos into order?**

---

## SLIDE 4: Understanding Dependencies

**By dependencies, we mean:** The DLL files of packages—whether from NuGet or manually created and managed by your team.

**Dependency management is a core feature of NuGet.** Managing dependencies for a single project? Straightforward. For 10 projects? Manageable. For 100 projects? Challenging. For 250+ projects across multiple solutions? **That's where it breaks down.**

As these dependencies grow in number, managing them consistently becomes nearly impossible without the right approach.

**This is where the real problems begin.**

---

## SLIDE 5: The Root Causes - Dependency Hell

**Why does this happen?** Let me break down the root causes:

**First: Multiple SME teams in a single repo.** Teams don't always ensure consistency across the codebase. Not all impact areas are effectively covered when changes are made.

**Second: Transitive dependencies are real.** NuGet only updates strict dependencies. You only discover you need to update a transitive dependency when it breaks at runtime—and debugging that? **That's the real mess.**

**Third: Legacy systems have their own challenges.** Half a dozen more scenarios emerge when dealing with 15-20 year old codebases.

**All of this leads to what we commonly call "dependency hell."**

**But here's the thing:** It doesn't have to be this way.

---

## SLIDE 6: Case Study 1 - The Legacy World We Inherited

**Let me share our first case study.** This is the world we inherited.

---

## SLIDE 7: Case Study 1 - The Reality

**Picture this legacy codebase:**

- **Multiple solution files**—which means, on average, **10 times more .csproj files**
- A mix of **websites, console applications, Windows services, libraries**
- Many targeting **different frameworks**: .NET Framework, .NET Standard, .NET Core, and .NET unified frameworks

**Now, depending on the age of the codebase—15, 20, 25 years—**the versions start differing dramatically. You have .NET Framework projects, then .NET Standard, then .NET Core, and now .NET unified frameworks.

**Here's the painful truth:** Every organization wants its talent to focus on new development. But the reality? **Talent often gets stuck managing backward compatibility across projects on varying frameworks.**

**The result?** Every solution lives its own life. Its own package versions. Its own rules. Its own problems.

**This is not sustainable.**

---

## SLIDE 8: The Visual Reality

**In my experience with legacy codebases, this is what it felt like:**

Back in those days, while writing what we call "legacy" today, **loose coupling and single responsibility principle were sitting in the back seat.**

If not at the code level, then certainly in terms of project structure and maintenance.

**We needed a better way.**

---

## SLIDE 9: Modernization Was No Longer Optional

**Hence, modernization was no longer optional.**

The goal? **A solution with a single source of truth.** Instead of each project living its own life, we needed streamlined dependencies and consistent versions across the entire codebase.

**This is where our journey began.**

---

## SLIDE 10: Case Study 2 - The Security Mandate

**Now, let me share our second case study.** This one came as a requirement from our client.

---

## SLIDE 11: Case Study 2 - The Snyk Challenge

**There's an application called Snyk.** For those not familiar:

**Snyk is a developer security platform** that identifies security vulnerabilities in an application's entire stack. Think of it like SonarQube, but for security. SonarQube finds code smells and technical debt. **Snyk finds security vulnerabilities** and generates reports with proposed solutions.

**The problem?** Our client mandated we update all vulnerable packages.

**For legacy systems, this is not as simple as it looks.**

---

## SLIDE 12: Case Study 2 - The Manual Nightmare

**Here's what happened:**

We worked on upgrading a package called `System.Text.Json`. Our codebase has **more than 250 projects** in total, and we found this package in **almost 128 projects**.

**The process?**
- **Manual updates** across 128 files
- Ensuring unit tests and functionality remain intact
- **Merge conflicts** when another developer works on a different package upgrade affecting the same projects
- Individual dev testing, then resolving merge conflicts, then integration testing
- **And QA hasn't even entered the picture yet**

**But wait, there's more:**
- **Transitive dependencies.** Upgrading one package doesn't mean you're done with one package. `System.Text.Json` had **8 or 9 dependent packages**, which means more affected projects and more possibilities for merge conflicts.

**QA can regression test at the end and run automation**, but this whole model? **It's unscalable. It's rigid.**

**And here's the kicker:** All of this is manual effort. And when a similar requirement comes after 6 months or a year? **The whole cycle begins again.**

**Because even if package versions are now consistent, there's no central point to update.**

**This is the problem we're solving today.**

---

## SLIDE 13: The Solution - Central Package Management

**This is exactly where NuGet's Central Package Management comes into the picture.**

**CPM was introduced by Microsoft and the .NET Foundation in April 2022.** It's not experimental. It's production-ready. It's battle-tested.

**And it solves exactly the problems we've been discussing.**

---

## SLIDE 14: Why CPM?

**CPM became the most reasonable choice for the scenarios we discussed.**

We needed:
- **Central governance**—one place to manage all versions
- **Predictability in builds and deployment**—consistent behavior
- **Consistent package versioning** across the entire codebase

**With CPM, dependency drift becomes impossible.** Your application starts behaving like a unified product once again.

**This is the transformation we're talking about.**

---

## SLIDE 15: How CPM Works - The Single Source of Truth

**Let me explain how CPM works.**

**One thing is clear:** CPM manages **one single file** at the root of your monorepo—where the `.git` folder exists. This file manages **all package versions**, and the entire codebase looks for package versions from this file, **not from individual .csproj project files**.

**This common file is called `Directory.Packages.props`.**

**Think of it as the policy center for dependencies.**

**You update once—every project follows.**
- **No exceptions.**
- **No surprises.**
- **No drift.**

**We'll see exactly how this works in code in a moment.**

---

## SLIDE 16: Transitive Pinning

**CPM includes a powerful feature called "Transitive Pinning."**

You pin down to a certain version, and **all transitive dependencies—dependencies of dependencies—use consistent versions** across the entire solution.

**This prevents hidden version conflicts** that only surface at runtime.

**This is game-changing for enterprise solutions.**

---

## SLIDE 17: Automatic Propagation

**Here's the magic:** This central policy file ensures simplified updates.

When you update a package through a project's NuGet Package Manager, **the changes automatically reflect in `Directory.Packages.props`**. And all projects that refer to that package now receive the latest version on the next build.

**One update. Everywhere. Automatically.**

**This is the efficiency gain we're talking about.**

---

## SLIDE 18: Enabling CPM - It's Simple

**How do we enable CPM?** It's remarkably simple.

**Step 1:** Create the file `Directory.Packages.props` at your codebase root folder.

**Step 2:** Add this property group and set `ManagePackageVersionsCentrally` to `true`.

**That's it for enabling CPM.**

**But we need two prerequisites:**
1. **CSProj files must not have package versions**—we remove the `Version` attribute from all package references
2. **All projects must be SDK-style**—we'll talk about this next

**CPM offers several powerful features:**
- Implicit versioning
- Version overrides
- Global packages

**But first, let's address SDK-style projects.**

---

## SLIDE 19: SDK-Style Projects - The Foundation

**Before we wrap up the technical details, let's talk about SDK-style and non-SDK-style projects.**

**SDK-style projects were introduced with .NET Core.** You can uniquely identify an SDK-style project by its project header: `<Project Sdk="Microsoft.NET.Sdk">`.

**Why does this matter?**

**SDK-style projects offer:**
- **Minimal XML**—much cleaner project files
- **Auto-include files**—no need to explicitly mention every file
- **Simplified management**—fewer merge conflicts
- **No packages.config**—dependencies are in the project file
- **Visible transitive dependencies**—you can see what's being pulled in

**For legacy .NET Framework projects:** You can upgrade from non-SDK to SDK-style using **Microsoft's Upgrade Assistant**. It automates the conversion process.

**SDK-style is the foundation that makes CPM possible.**

---

## SLIDE 20: Code Demonstration

**Now, let's see what we've discussed in actual code.**

[**DEMO: Show side-by-side comparison of without-CPM vs with-CPM project files**]

**Here's what you'll see:**
- **Without CPM:** Multiple `.csproj` files, each with explicit versions, showing intentional version drift
- **With CPM:** Clean `.csproj` files without versions, and one `Directory.Packages.props` file managing everything

**The difference is immediately visible.**

---

## SLIDE 21: Multi-Repo Architecture

**Now, you might be thinking: "This works for monorepos, but what about multi-repo architectures?"**

**I explored this, and I found two convincing approaches:**

---

## SLIDE 22: Multi-Repo Solutions

**First approach—the recommended way:** Use CPM with a `Directory.Packages.props` file at the root of **each repository**. Each repo manages its own versions, but within that repo, you get all the benefits of CPM.

**Second approach—for shared governance:** Publish `Directory.Packages.props` as a **versioned package** over an internal NuGet repository. This can be shared across projects and repos. You can use Azure Artifacts or GitHub Packages based on your requirements.

**Both approaches work. Choose based on your organizational structure.**

---

## SLIDE 23: Critical Considerations

**To conclude the technical discussion, let me share what needs strong attention when upgrading to CPM:**

**First: Never ignore transitive dependencies.** That's where issues hide. CPM helps, but you still need to understand your dependency graph.

**Second: Don't just update packages to any version.** Research on community forums. Check how the package version is performing in the market. Are there known vulnerabilities? What's the adoption rate?

**Third: After CPM implementation, define regression testing boundaries.** If the impact of a change is unclear, regression testing will be needed. **Define these boundaries with Dev and QA in sync** before you start.

**CPM saves cost and effort by many folds, but only if implemented thoughtfully.**

---

## SLIDE 24: Resources & Lessons Learned

**As I promised, here are the resources I found useful during our migration journey:**

**Microsoft Documentation:**
- Central Package Management official docs
- Upgrade Assistant for SDK-style migration
- NuGet best practices

**Tools:**
- Microsoft Upgrade Assistant
- NuGet Package Explorer
- Snyk for vulnerability scanning

**Community:**
- NuGet GitHub discussions
- .NET Foundation resources

**I'll share these links in the follow-up materials.**

---

## SLIDE 25: Q&A and Closing

**Thank you for your attention.**

**My name is Archit Sajjan, and I'm now open to questions.**

**Before we wrap up, let me leave you with this:**

**CPM is not just a technical improvement.** It's a **strategic investment** in:
- **Operational excellence**—faster security response, predictable builds
- **Risk reduction**—eliminate version drift, prevent runtime conflicts
- **Team velocity**—less time on maintenance, more time on features

**The question isn't whether you should adopt CPM. The question is: How soon can you start?**

**Thank you, and I look forward to your questions.**

---

## PRESENTATION NOTES

### Key Delivery Tips:

1. **Pause after Slide 12** - Let the pain sink in. This is the emotional hook.

2. **Emphasize Slide 15** - This is the "aha moment." Make it clear and visual.

3. **Demo on Slide 20** - If possible, show actual code. If not, use the diagrams from VISUAL_DEPENDENCY_DIAGRAMS.md.

4. **Energy Management:**
   - **High energy** on problem slides (3-12)
   - **Confident, clear** on solution slides (13-18)
   - **Practical, grounded** on implementation slides (19-23)

5. **Audience Engagement:**
   - Ask: "How many of you have faced this?" after Slide 12
   - Ask: "Who here manages 100+ projects?" after Slide 7
   - Use rhetorical questions to maintain engagement

6. **Timing:**
   - Problem section: 10-12 minutes
   - Solution section: 12-15 minutes
   - Implementation: 5-7 minutes
   - Q&A: 5-10 minutes

### Visual Aids to Use:

- Use diagrams from VISUAL_DEPENDENCY_DIAGRAMS.md
- Show actual code snippets from the POC
- Use the comparison table from CPM_SHOWCASE.md
- Display the risk assessment matrix

### Closing Strong:

End with the ROI calculation and payback period. Make it tangible. Make it urgent. Make it actionable.

---

**Document Version:** 2.0  
**Last Updated:** 2024  
**Status:** Enterprise-Ready Presentation Transcript

