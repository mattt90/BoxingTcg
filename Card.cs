namespace BoxingTcg;

public class Card
{
    public string Name { get; set; } = string.Empty;
    public string MessageFormat { get; set; } = string.Empty;
    public List<PunchType> Types { get; set; } = new();
    public int BodyDefense { get; set; }
    public int HeadDefense { get; set; }
    public int Defense { get; set; }
    public int Health { get; set; }
    public int BodyAttack { get; set; }
    public int HeadAttack { get; set; }
    public int TrueDamage { get; set; }
    public int Attack { get; set; }
    public int StaminaCost { get; set; }
}

/*                  att sta
 * jab head/body    10  1
 * cross head/body  20  2
 * lead hook        20  2
 * rear hook        30  3
 * lead uppercut    30  3
 * rear uppercut    40  4
 * lead body hook   
 * rear body hook
*/

/*
 * slip
 * weave
 * pull back
 * duck
 * dip
 * shuffle #gain health
*/