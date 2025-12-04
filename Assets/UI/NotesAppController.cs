using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

class Note
{
    public string Title;
    public string Text;
}

public class NotesAppController : MonoBehaviour
{
    private List<Note> _notes = new List<Note>();

    private VisualElement _root; 
    private VisualElement _notesListContainer; 

    private TextField _nameField;
    private TextField _noteField;
    private Button _addButton;
    private Button _clearButton;
    private Button _changeThemeButton;

    private Label _detailTitleLabel;
    private Label _detailTextLabel;

    private bool _isDarkMode = false;
    private const string DarkModeClassName = "theme-dark";

    private void OnEnable()
    {
        var uiDocument = GetComponent<UIDocument>();
        if (uiDocument == null)
        {
            Debug.LogError("UIDocument component no trobat!");
            return;
        }

        _root = uiDocument.rootVisualElement;

        _nameField = _root.Q<TextField>("nameField");
        _noteField = _root.Q<TextField>("noteField");
        _addButton = _root.Q<Button>("addButton");
        _clearButton = _root.Q<Button>("clearButton");
        _changeThemeButton = _root.Q<Button>("themeButton"); 

        _notesListContainer = _root.Q<VisualElement>("notesListContainer");

        _detailTitleLabel = _root.Q<Label>("detailTitleLabel");
        _detailTextLabel = _root.Q<Label>("detailTextLabel");

        if (_addButton != null)
            _addButton.clicked += OnAddNoteClicked;

        if (_clearButton != null)
            _clearButton.clicked += OnClearClicked;

        if (_changeThemeButton != null)
            _changeThemeButton.clicked += OnChangeThemeClicked;
    }

    private void OnAddNoteClicked()
    {
        if (_nameField == null || _noteField == null) return;

        if (string.IsNullOrWhiteSpace(_nameField.value) || string.IsNullOrWhiteSpace(_noteField.value))
        {
            Debug.LogWarning("Els camps no poden estar buits!");
            return;
        }

        var note = new Note
        {
            Title = _nameField.value,
            Text = _noteField.value
        };
        _notes.Add(note);

        if (_notesListContainer != null)
        {
            var noteButton = new Button();
            noteButton.text = note.Title;

            noteButton.userData = note;

            noteButton.clicked += () =>
            {
                var n = (Note)noteButton.userData;
                ShowNoteDetail(n);
            };

            _notesListContainer.contentContainer.Add(noteButton);
        }

        _nameField.value = "";
        _noteField.value = "";
    }

    private void ShowNoteDetail(Note note)
    {
        if (note == null) return;
        if (_detailTitleLabel != null) _detailTitleLabel.text = note.Title;
        if (_detailTextLabel != null) _detailTextLabel.text = note.Text;
    }

    private void OnClearClicked()
    {
        if (_nameField != null) _nameField.value = "";
        if (_noteField != null) _noteField.value = "";

        if (_detailTitleLabel != null) _detailTitleLabel.text = "Selecciona una nota";
        if (_detailTextLabel != null) _detailTextLabel.text = "";
    }

    private void OnChangeThemeClicked()
    {
        if (_root == null) return;

        _isDarkMode = !_isDarkMode;

        if (_isDarkMode)
        {
            _root.AddToClassList(DarkModeClassName);
            Debug.Log("Tema: FOSC");
        }
        else
        {
            _root.RemoveFromClassList(DarkModeClassName);
            Debug.Log("Tema: CLAR");
        }
    }
}