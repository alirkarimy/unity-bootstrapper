using System;
using System.Collections.Generic;
using UnityEngine;

public class SocketHandler
{
    public string Key;

    public Action<string, Dictionary<string, object>> ChildChanged;

    public static SocketHandler RootReference { get; internal set; }

    internal SocketHandler Child(string gameId)
    {
        throw new NotImplementedException();
    }

    internal object GetValueAsync(Action<SnapshotResult,Dictionary<string,object>> onValueReady)
    {
        throw new NotImplementedException();
    }

    internal SocketHandler Push()
    {
        throw new NotImplementedException();
    }

    internal object RemoveValueAsync(Action<SnapshotResult> onValueRemoved)
    {
        throw new NotImplementedException();
    }

    internal object SetValueAsync(Dictionary<string, object> data, Action<SnapshotResult> onValueWrote)
    {
        throw new NotImplementedException();
    }

    internal object UpdateChildrenAsync(Dictionary<string, object> updates, Action<SnapshotResult> onValueWrote )
    {
        throw new NotImplementedException();
    }
}
public enum SnapshotResult
{
    Success,
    Failure
}