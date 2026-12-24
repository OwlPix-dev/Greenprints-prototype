using System;
using System.Collections.Generic;

public class IntToFloatNode : NodeConfig
{
    public override void Active(Node node)
    {
        int value = Convert.ToInt32(GetDataInputPinValue(node, 0));

        SetDataOutputPinValue(node, 1, value);
    }

    public override List<Pin> GetPins(Node owner, GreenprintsValueTypesData valueTypesData)
    {
        return new List<Pin>()
        {
              new DataInputPin("Value", owner, Greenprints, valueTypesData.IntValue)
            , new DataOutputPin("Convert", owner, Greenprints, valueTypesData.FloatValue)
        };
    }
}
