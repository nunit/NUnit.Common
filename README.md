# NUnit.Common

Types shared by the NUnit engine and its agents, packaged as `NUnit.Common`.

This code was moved here from [nunit/nunit-console](https://github.com/nunit/nunit-console) so that it
is versioned separately from the engine and console. Its earlier history, from before
`nunit.common` became a separate assembly, remains in that repository.

## Building

```
build -t Test
build -t Package
```

`build` wraps the [NUnit.Cake.Recipe](https://github.com/nunit/NUnit.Cake.Recipe) Cake script.
The GitHub Actions workflows follow the standard templates kept with the recipe, in
[NUnit.Cake.Recipe/templates/github-actions](https://github.com/nunit/NUnit.Cake.Recipe/tree/main/templates/github-actions).
