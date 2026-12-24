using UnityEngine;

[CreateAssetMenu(fileName = "GreenprintsUIData", menuName = "Greenprints/UIData")]
public class GreenprintsUIData : ScriptableObject
{
    [SerializeField] private string _workZoneClassName;

    [Space]

    [SerializeField] private string _canvasScrollerClassName;
    [SerializeField] private string _canvasClassName;

    [Space]

    [SerializeField] private string _nodesLayerName;
    [SerializeField] private string _pinsConnectionsLayerName;

    [Space]

    [SerializeField] private string _nodeManagerBtnClassName;
    [SerializeField] private string _availableNodesContainerClassName;
    [SerializeField] private string _availableNodeClassName;

    [Space]

    [SerializeField] private string _dragNodeNameClassName;

    [Space]

    [SerializeField] private string _nodeContainerClassName;
    [SerializeField] private string _nodeTitleClassName;
    [SerializeField] private string _nodePinsZoneClassName;
    [SerializeField] private string _nodePinsContainerClassName;
    [SerializeField] private string _nodePinsSpaceClassName;
    [SerializeField] private string _nodePinContainerClassName;
    [SerializeField] private string _nodePinClassName;
    [SerializeField] private string _nodePinNameClassName;
    [SerializeField] private string _nodePinInputFieldClassName;

    [Space]

    [SerializeField] private Color _nodePinsZoneBgColor = new Color(66, 66, 66);
    [SerializeField] private Color _nodePinNameColor = new Color(200, 200, 200);

    [SerializeField] private int _numbersInputFieldWidth = 46;
    [SerializeField] private int _textInputFieldWidth = 76;

    [SerializeField] private float _inputFieldBorderWidth = 3f;
    [SerializeField] private float _inputFieldTextSize = 16f;

    [SerializeField] private Vector4 _inputFieldPadding = new Vector4(3, 5, 3, 5);

    [Space]

    [SerializeField] private PinUIData _intPinUIData;
    [SerializeField] private PinUIData _floatPinUIData;
    [SerializeField] private PinUIData _boolPinUIData;
    [SerializeField] private PinUIData _stringPinUIData;
    [SerializeField] private PinUIData _executionPinUIData;

    [Space]

    [SerializeField] private string _pinWirePointClassName;

    [SerializeField] private float _pinWireWidth = 4f;

    public string WorkZoneClassName => _workZoneClassName;

    public string CanvasScrollerClassName => _canvasScrollerClassName;
    public string CanvasClassName => _canvasClassName;

    public string NodesLayerName => _nodesLayerName;
    public string PinsConnectionsLayerName => _pinsConnectionsLayerName;

    public string NodeManagerBtnClassName => _nodeManagerBtnClassName;
    public string AvailableNodesContainerClassName => _availableNodesContainerClassName;
    public string AvailableNodeClassName => _availableNodeClassName;

    public string DragNodeNameClassName => _dragNodeNameClassName;

    public string NodeContainerClassName => _nodeContainerClassName;
    public string NodeTitleClassName => _nodeTitleClassName;
    public string NodePinsZoneClassName => _nodePinsZoneClassName;
    public string NodePinsContainerClassName => _nodePinsContainerClassName;
    public string NodePinsSpaceClassName => _nodePinsSpaceClassName;
    public string NodePinContainerClassName => _nodePinContainerClassName;
    public string NodePinClassName => _nodePinClassName;
    public string NodePinNameClassName => _nodePinNameClassName;
    public string NodePinInputFieldClassName => _nodePinInputFieldClassName;

    public Color NodePinsZoneBgColor => _nodePinsZoneBgColor;
    public Color NodePinNameColor => _nodePinNameColor;

    public int NumbersInputFieldWidth => _numbersInputFieldWidth;
    public int TextInputFieldWidth => _textInputFieldWidth;

    public float InputFieldBorderWidth => _inputFieldBorderWidth;
    public float InputFieldTextSize => _inputFieldTextSize;

    public Vector4 InputFieldPadding => _inputFieldPadding;

    public PinUIData IntPinUIData => _intPinUIData;
    public PinUIData FloatPinUIData => _floatPinUIData;
    public PinUIData BoolPinUIData => _boolPinUIData;
    public PinUIData StringPinUIData => _stringPinUIData;
    public PinUIData ExecutionPinUIData => _executionPinUIData;

    public string PinWirePointClassName => _pinWirePointClassName;

    public float PinWireWidth => _pinWireWidth;
}
