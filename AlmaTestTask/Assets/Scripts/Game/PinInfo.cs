using UnityEngine;

public enum PlaceType
{
    City,
    Park,
    Sight,
    Mountain,
    Unknown
}

public class PinInfo 
{
    public Sprite PlaceSprite;
    public string PlaceName;
    public string PlaceDescription;
    public PlaceType PlaceType;
    public AudioClip AudioClip;
}