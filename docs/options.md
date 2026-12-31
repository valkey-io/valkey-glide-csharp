# Options

An option type is a public enum, struct, or class that represents one or more
arguments to a Valkey command. Callers pass option types to command methods.

Examples:

- [`ExpireCondition`](../sources/Valkey.Glide/Commands/Options/ExpireCondition.cs) enum
- [`SortedSetAddOptions`](../sources/Valkey.Glide/abstract_APITypes/SortedSetAddOptions.cs) struct
- [`SetExpiryOptions`](../sources/Valkey.Glide/Commands/Options/SetExpiryOptions.cs) class

This document gives guidelines for developers who work on option types. The
goals are a public API that is consistent, documented, and easy to use, and code
that is easy to understand and change.

_This is a work in progress. Additional documentation will be added soon._
