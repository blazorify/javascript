# Blazorify.JavaScript (Experiment)
A powerful C# library designed to seamlessly integrate JavaScript functionality 
into your Blazor applications. By providing a natural and intuitive C# interface, 
it eliminates the need for complex JavaScript interop techniques, 
making it easier than ever to leverage the vast ecosystem of JavaScript libraries 
and APIs directly from your C# code.

## Installation
Install the library through the NuGet Package Manager or with following command:
```bash
dotnet add package Blazorify.JavaScript
```

## Usage
```CSharp
JavaScriptMapper.Execute<Window>(window => window.location.href);
```
will translate to `window.location.href`, executed in browser's context 
and will return `string` value of the window's current URL.

```
JavaScriptMapper.Execute<HTMLElement>(this.elementRef, element => element.classList.add("test"));
```
will translate to `document.getElementById('00000000-0000-0000-0000-000000000000').classList.add('test')`
using `ElementReference`'s ID, will call the method in browser's context
and will return `void`, same as `classList.add()` does in Javascript.

```
JavaScriptMapper.Execute<Element, String>(elementRef, element => element.getAttribute("data-value"));
```
will translate to `document.getElementById('00000000-0000-0000-0000-000000000000').getAttribute('data-value')`
using `ElementReference`'s ID, will call the method in browser's context
and will return `string`, same as `element.getAttribute('data-value')` does in Javascript.

## Documentation

## Prerequisites

## Contributing
