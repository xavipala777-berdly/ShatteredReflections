using UnityEditor;
using UnityEngine;

namespace SR_MXM
{
    //no lo uso pero no està de menos tenerlo por si a caso...
    public interface IEquipable
    {
        StatModifier GetStatModifier();
    }
}