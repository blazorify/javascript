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
// Get current location from JavaScript
var currentUrl = await this.JSRuntime.InvokeAsync<Window>(window => window.location.href);

// Get innerText value of an element passed as ElementReference
var innerText = await this.JSRuntime.InvokeAsync<HTMLElement>(this.elementRef, element => element.innerText);

// Get [data-value] attribute of an element passed as ElementReference
var dataValue = await this.JSRuntime.InvokeAsync<Element>(this.elementRef, element => element.getAttribute("data-value"));

// Adds "text-danger", "lead" and "mb-0" classes to an element passed as ElementReference
await this.JSRuntime.InvokeAsync<HTMLElement>(this.elementRef, element => element.classList.add("text-danger", "lead", "mb-0"));
```

## Documentation

## Prerequisites

## Contributing
