# Glossary

This document defines terms used consistently throughout Valkey GLIDE C#, including code, comments,
documentation and tests.

## [Batch](https://glide.valkey.io/concepts/client-features/batch-commands/)

A group of commands that the client sends to the server together.

## [Command](https://valkey.io/commands/)

An operation that the server runs (e.g. [`HGETALL`](https://valkey.io/commands/hgetall/)).

## Command argument

A value in a command that the client sends to the server (e.g. the key `user:1` in `HGETALL user:1`).

## Command builder

An internal method in [`Request.*.cs`](../sources/Valkey.Glide/Internals/) that
creates the [`Cmd<R, T>`](../sources/Valkey.Glide/Internals/Cmd.cs) for a [command method](#command-method),
which contains the request type, the command arguments and the response converter.

## [Command group](https://valkey.io/commands/)

A category of related commands, such as hash or stream commands, as grouped in the Valkey command reference.
Command methods for a command group are in `{Group}Commands` files (e.g. `IBaseClient.HashCommands.cs`).

## [Command method](commands.md)

A public method that sends a command to the server or adds it to a batch (e.g. [`HashGetAsync`](../sources/Valkey.Glide/Client/IBaseClient.HashCommands.cs) and
[`Batch.HashGet`](../sources/Valkey.Glide/Pipeline/BaseBatch.HashCommands.cs)). Command methods include the methods of Valkey GLIDE clients, StackExchange.Redis
compatibility interfaces, batches and server module classes.

## [glide-core](https://glide.valkey.io/concepts/architecture/rust-core-design/)

The Rust library that manages connections to the server, routes commands and implements the Valkey
protocol. Each Valkey GLIDE client calls glide-core over FFI.

## [Option](options.md)

A public enum, struct or class that represents one or more [command arguments](#command-argument)
and that users pass to [command methods](#command-method).

## Pipeline

A [batch](#batch) that is not atomic. Commands from other clients can run between its commands.

## Reply

The value that the server sends for a [command](#command). glide-core converts the reply to a
response for the client.

## Response

The value that [glide-core](#glide-core) returns to the client for a command. A
[response converter](#response-converter) converts it to a public API type.

## Response converter

A function that converts the response from [glide-core](#glide-core) to the type that a
[command method](#command-method) returns.

## [Server module](https://valkey.io/topics/modules-intro/)

A server extension that adds commands (e.g. [Valkey Search](https://valkey.io/topics/search/)).

## [Transaction](https://valkey.io/topics/transactions/)

A [batch](#batch) that the server executes in a single step (an atomic batch).

## Variant

One of several [command methods](#command-method) with the same name that take different parameters
(see [Variants Instead of Optional Parameters](commands.md#variants-instead-of-optional-parameters)).
