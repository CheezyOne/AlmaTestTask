using System;
using UnityEngine;

public static class EventBus
{
    public static Action<Pin> OnPinCreated;
    public static Action<Pin> OnPinSaved;
    public static Action<Pin> OnPinDeleted;
    public static Action<Pin> OnPinClicked;
}