using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class CompareNumbersNode : NodeConfig
{
    public override void Active(Node node)
    {
        float number1 = Convert.ToSingle(GetDataInputPinValue(node, 0));
        float number2 = Convert.ToSingle(GetDataInputPinValue(node, 1));

        SetDataOutputPinValue(node, 2, Compare(number1, number2));
    }

    public override List<Pin> GetPins(Node owner, GreenprintsValueTypesData valueTypesData)
    {
        return new List<Pin>()
        {
            new DataInputPin("Number 1", owner, Greenprints, valueTypesData.FloatValue),
            new DataInputPin("Number 2", owner, Greenprints, valueTypesData.FloatValue),
            new DataOutputPin("Result", owner, Greenprints, valueTypesData.BoolValue)
        };
    }

    public abstract bool Compare(float number1, float number2);
}
