using Terminal.Gui;
using Plate.GridGraph.Core.Models;

namespace Plate.GridGraph.UI;

/// <summary>
/// Property panel for editing node properties.
/// Displays and allows editing of node name, color, and custom properties.
/// </summary>
public class PropertyPanel : FrameView
{
    private NodeMetadata? _currentNode;
    private TextField? _nameField;
    private Label? _typeLabel;
    private ComboBox? _colorCombo;
    private readonly List<(Label Label, TextField Field, string Key)> _customPropertyFields = new();

    public event EventHandler<NodeMetadata>? NodePropertyChanged;

    public PropertyPanel() : base("Properties")
    {
        X = 0;
        Y = 0;
        Width = Dim.Fill();
        Height = Dim.Fill();
        Border = new Border { BorderStyle = BorderStyle.Single };
    }

    /// <summary>
    /// Display and allow editing of a node's properties
    /// </summary>
    public void ShowNode(NodeMetadata? node)
    {
        _currentNode = node;
        RefreshDisplay();
    }

    /// <summary>
    /// Refresh the property display
    /// </summary>
    private void RefreshDisplay()
    {
        // Clear all existing controls
        RemoveAll();
        _customPropertyFields.Clear();

        if (_currentNode == null)
        {
            // Show "No selection" message
            var noSelectionLabel = new Label("No node selected")
            {
                X = 1,
                Y = 1,
                ColorScheme = Colors.ColorSchemes["Base"]
            };
            Add(noSelectionLabel);
            return;
        }

        int yOffset = 1;

        // Node name section
        var nameLabel = new Label("Name:")
        {
            X = 1,
            Y = yOffset++
        };
        Add(nameLabel);

        _nameField = new TextField(_currentNode.DisplayName)
        {
            X = 1,
            Y = yOffset++,
            Width = Dim.Fill(1)
        };
        _nameField.TextChanged += (oldValue) => OnNameChanged();
        Add(_nameField);

        yOffset++;

        // Node type (read-only)
        _typeLabel = new Label($"Type: {_currentNode.TypeName}")
        {
            X = 1,
            Y = yOffset++
        };
        Add(_typeLabel);

        yOffset++;

        // Color picker
        var colorLabel = new Label("Color:")
        {
            X = 1,
            Y = yOffset++
        };
        Add(colorLabel);

        var colorNames = Enum.GetNames<NodeColor>().ToList();
        _colorCombo = new ComboBox()
        {
            X = 1,
            Y = yOffset++,
            Width = 20,
            Height = 5
        };
        _colorCombo.SetSource(colorNames);
        _colorCombo.Text = _currentNode.Color.ToString();
        _colorCombo.SelectedItemChanged += (args) => OnColorChanged();
        Add(_colorCombo);

        yOffset += 2;

        // Position and size (read-only for now)
        var positionLabel = new Label($"Position: ({_currentNode.Position.X}, {_currentNode.Position.Y})")
        {
            X = 1,
            Y = yOffset++
        };
        Add(positionLabel);

        var sizeLabel = new Label($"Size: {_currentNode.Size.Width}×{_currentNode.Size.Height}")
        {
            X = 1,
            Y = yOffset++
        };
        Add(sizeLabel);

        yOffset++;

        // Custom properties section
        if (_currentNode.Properties.Count > 0)
        {
            var customPropsHeader = new Label("Custom Properties:")
            {
                X = 1,
                Y = yOffset++,
                ColorScheme = Colors.ColorSchemes["Menu"]
            };
            Add(customPropsHeader);

            yOffset++;

            foreach (var (key, value) in _currentNode.Properties)
            {
                var propLabel = new Label($"{key}:")
                {
                    X = 1,
                    Y = yOffset++
                };
                Add(propLabel);

                var propField = new TextField(value?.ToString() ?? "")
                {
                    X = 1,
                    Y = yOffset++,
                    Width = Dim.Fill(1)
                };

                var propertyKey = key; // Capture for closure
                propField.TextChanged += (e) => OnCustomPropertyChanged(propertyKey, propField.Text.ToString() ?? "");

                Add(propField);
                _customPropertyFields.Add((propLabel, propField, key));
                yOffset++;
            }
        }

        // Add button to add new custom property
        yOffset++;
        var addPropertyButton = new Button("Add Property")
        {
            X = 1,
            Y = yOffset++
        };
        addPropertyButton.Clicked += () => OnAddPropertyClicked();
        Add(addPropertyButton);
    }

    private void OnNameChanged()
    {
        if (_currentNode != null && _nameField != null)
        {
            _currentNode.DisplayName = _nameField.Text.ToString() ?? "";
            NodePropertyChanged?.Invoke(this, _currentNode);
        }
    }

    private void OnColorChanged()
    {
        if (_currentNode != null && _colorCombo != null)
        {
            if (Enum.TryParse<NodeColor>(_colorCombo.Text.ToString(), out var color))
            {
                _currentNode.Color = color;
                NodePropertyChanged?.Invoke(this, _currentNode);
            }
        }
    }

    private void OnCustomPropertyChanged(string key, string value)
    {
        if (_currentNode != null)
        {
            _currentNode.Properties[key] = value;
            NodePropertyChanged?.Invoke(this, _currentNode);
        }
    }

    private void OnAddPropertyClicked()
    {
        if (_currentNode == null) return;

        // Show dialog to get property name and value
        var dialog = new Dialog("Add Custom Property", 50, 10);

        var nameLabel = new Label("Property Name:")
        {
            X = 1,
            Y = 1
        };
        dialog.Add(nameLabel);

        var nameField = new TextField("")
        {
            X = 1,
            Y = 2,
            Width = Dim.Fill(1)
        };
        dialog.Add(nameField);

        var valueLabel = new Label("Property Value:")
        {
            X = 1,
            Y = 4
        };
        dialog.Add(valueLabel);

        var valueField = new TextField("")
        {
            X = 1,
            Y = 5,
            Width = Dim.Fill(1)
        };
        dialog.Add(valueField);

        var okButton = new Button("OK")
        {
            X = Pos.Center() - 10,
            Y = 7,
            IsDefault = true
        };
        okButton.Clicked += () =>
        {
            var propName = nameField.Text.ToString() ?? "";
            var propValue = valueField.Text.ToString() ?? "";

            if (!string.IsNullOrWhiteSpace(propName))
            {
                _currentNode.Properties[propName] = propValue;
                RefreshDisplay();
                NodePropertyChanged?.Invoke(this, _currentNode);
            }

            Application.RequestStop();
        };
        dialog.AddButton(okButton);

        var cancelButton = new Button("Cancel");
        cancelButton.Clicked += () => Application.RequestStop();
        dialog.AddButton(cancelButton);

        Application.Run(dialog);
    }

    /// <summary>
    /// Get the currently displayed node
    /// </summary>
    public NodeMetadata? CurrentNode => _currentNode;
}
