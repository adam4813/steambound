# Steambound - Copilot Instructions

## Active Technologies

- C# 9.0+ (Unity 6)

### Key Principles

- **Vertical Slice Development**: Complete depth for features, but feature breadth may be limit4ed
- **Pragmatic Clean Code**: Interfaces + simplicity, no over-engineering
- **Rule of Three**: Don't abstract until 3rd duplication
- **GoF Patterns**: Use when they make code more obvious/maintainable, not speculatively

### Before Making Code Changes

1. Use interfaces for swappable components
2. Keep classes and functions focused on single responsibilities

### Code Structure Guidelines

These are guidelines, not hard limits. Prioritize readability and cohesion:

- **Classes**: ~200 lines, at most, guideline; split when responsibilities blur
- **Functions**: ~50 lines, at most, guideline; extract when doing multiple things
- **Nesting**: ~3 levels, at most, guideline; extract when readability suffers

A longer class with clear single responsibility is better than artificially splitting cohesive logic.

### Commit Checkpoints

Make commits regularly after completing logical units of work. Do not stop or yield control to the user—just commit and continue.

**Rules**:
- Only commit when code compiles/builds successfully
- If partial implementation cannot build, note it in commit message and continue
- Use descriptive commit messages reflecting what was completed
- Example: `complete Feature 3 - Data models`
- **NEVER use `git add -A` or `git add .`** - always explicitly stage specific files you changed
- Use `git add <file1> <file2> ...` to stage only the files you intentionally modified
- Review staged files with `git status` before committing if uncertain

### Forbidden Practices

- Premature abstraction (wait for 3rd duplication)
- Speculative generality (don't build for imagined futures)
- Unnecessary architectural layers
- Over-engineered patterns when simple solutions suffice
