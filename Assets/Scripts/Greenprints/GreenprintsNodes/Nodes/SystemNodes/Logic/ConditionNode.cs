using System.Collections.Generic;
using UnityEngine;

public class ConditionNode : NodeConfig
{
    public override void Active(Node node)
    {
        bool condition = (bool)GetDataInputPinValue(node, 1);

        if (condition)
        {
            ActiveExecutionOutputPin(node, 2);
        }
        else
        {
            ActiveExecutionOutputPin(node, 3);
        }
    }

    public override List<Pin> GetPins(Node owner, GreenprintsValueTypesData valueTypesData)
    {
        return new List<Pin>()
        {
              new ExecutionInputPin("", owner, Greenprints)
            , new DataInputPin("Condition", owner, Greenprints, valueTypesData.BoolValue)
            , new ExecutionOutputPin("True", owner, Greenprints)
            , new ExecutionOutputPin("False", owner, Greenprints)
        };
    }
}
