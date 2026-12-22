using System;
using UnityEngine;

public class EventController
{
    private Action baseEvent;

    public void AddListner(Action listner) => baseEvent += listner;

    public void RemoveListner (Action listner) => baseEvent -= listner;

    public void InvokeEvent() => baseEvent?.Invoke();
}
