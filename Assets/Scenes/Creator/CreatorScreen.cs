using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed class CreatorScreen : MonoBehaviour
{
    private const int ScrollStep = 2;

    public List<Piece> pieces = new List<Piece>();
    public Grid worldGrid;
    public TMP_FontAsset font;
    public Texture2D goalFlagImage;
    public string initialDesign;

    [SerializeField] private RectTransform canvasRoot;
    [SerializeField] private List<CreatorCell> cells = new List<CreatorCell>();
    [SerializeField] private List<Button> cards = new List<Button>();
    [SerializeField] private Button eraseButton;
    [SerializeField] private Button saveButton;
    [SerializeField] private TMP_InputField nameInput;

    private CreatorBoard board;
    private Piece selected;
    private bool erasing;
    private int firstColumn;
    private Button leftArrow;
    private float savedUntil;
    private TextMeshProUGUI storageStatus;

    private readonly Dictionary<QuestionBlockContent, Piece> extras =
        new Dictionary<QuestionBlockContent, Piece>();

    public CreatorBoard Board
    {
        get
        {
            return board;
        }
    }

    public GameObject CanvasObject
    {
        get
        {
            return canvasRoot.gameObject;
        }
    }

    private void Awake()
    {
        if (canvasRoot == null)
        {
            BuildUI();
        }
        else
        {
            InitializeModel();
        }

        RefreshCategory("ENEMIGOS", Category.Enemies);
        RefreshCategory("EXTRAS", Category.Extras);
        EnsureGridLines();
        EnsureStorageUI();
        ConnectButtons();
        Refresh();

        if (GetComponent<CreatorGameFlow>() == null)
        {
            gameObject.AddComponent<CreatorGameFlow>();
        }
    }

    private void InitializeModel()
    {
        firstColumn = 0;
        CreatorExtras.Configure(pieces);
        extras.Clear();

        foreach (Piece piece in pieces)
        {
            if (piece.is_containable)
            {
                extras.Add(piece.contentType, piece);
            }
        }

        board = new CreatorBoard(pieces);
        selected = null;

        if (pieces.Count > 0)
        {
            selected = pieces[0];
        }

        if (!string.IsNullOrEmpty(initialDesign))
        {
            LevelInformation level = ReadLevel(initialDesign);
            board.Load(level);
        }
    }

    private void ConnectButtons()
    {
        eraseButton.onClick.AddListener(SelectEraser);
        saveButton.onClick.AddListener(Save);

        for (int i = 0; i < cards.Count; i++)
        {
            int index = i;
            cards[i].onClick.AddListener(() => SelectPiece(index));
        }
    }

    private void SelectPiece(int index)
    {
        selected = pieces[index];
        erasing = false;
        Refresh();
    }

    private void SelectEraser()
    {
        erasing = true;
        Refresh();
    }

    private void Update()
    {
        if (!canvasRoot.gameObject.activeInHierarchy)
        {
            return;
        }

        if (savedUntil > 0 && Time.unscaledTime >= savedUntil)
        {
            saveButton.GetComponentInChildren<TextMeshProUGUI>().text = "Guardar";
            savedUntil = 0;
        }

        Keyboard keyboard = Keyboard.current;

        if (keyboard == null || nameInput.isFocused)
        {
            return;
        }

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            erasing = false;
            Refresh();
        }
    }

    public void NewLevel()
    {
        firstColumn = 0;
        board = new CreatorBoard(pieces);
        erasing = false;

        // Find the first name that is not already in use
        int number = 1;
        nameInput.text = "juego" + number;

        while (File.Exists(GetSavePath()))
        {
            number++;
            nameInput.text = "juego" + number;
        }

        Refresh();
    }

    private void ScrollBoard(int step)
    {
        firstColumn = Mathf.Max(0, firstColumn + step);
        Refresh();
    }

    public void Paint(int x, int y, bool rightClick)
    {
        int column = firstColumn + x;
        if (rightClick || erasing)
        {
            board.Erase(column, y);
        }
        else if (selected != null)
        {
            board.Place(selected.id, column, y);
        }

        Refresh();
    }

    public Piece GetExtra(QuestionBlockContent content)
    {
        return extras[content];
    }

    public void DropExtra(Piece extra, int x, int y)
    {
        board.Place(extra.id, firstColumn + x, y);
        Refresh();
    }

    public bool TryGetSpawn(out GameObject prefab, out Vector3 position)
    {
        prefab = null;
        position = Vector3.zero;

        if (board == null)
        {
            return false;
        }

        Placement start = board.GetStart();

        if (start == null)
        {
            return false;
        }

        prefab = board.Definition(start).gameObject;

        if (worldGrid == null)
        {
            position = new Vector3(start.column + 0.5f, start.row, 0);
        }
        else
        {
            Vector3Int cell = new Vector3Int(start.column, start.row, 0);
            Vector3 halfCell = new Vector3(worldGrid.cellSize.x / 2, 0, 0);
            position = worldGrid.CellToWorld(cell) + worldGrid.transform.TransformVector(halfCell);
        }

        return true;
    }

    // Saving and loading levels
    public string GetLevelName()
    {
        if (string.IsNullOrWhiteSpace(nameInput.text))
        {
            return "juego1";
        }

        return nameInput.text.Trim();
    }

    public string GetSavePath()
    {
        string fileName = "Creator-" + GetLevelName() + ".json";
        return Path.Combine(Application.persistentDataPath, fileName);
    }

    public void Save()
    {
        TextMeshProUGUI buttonText = saveButton.GetComponentInChildren<TextMeshProUGUI>();

        try
        {
            nameInput.text = GetLevelName();
            LevelInformation level = board.Export();
            level.name = GetLevelName();

            string path = GetSavePath();
            string temporaryPath = path + ".tmp";
            string json = JsonUtility.ToJson(level, true);

            Directory.CreateDirectory(Application.persistentDataPath);
            File.WriteAllText(temporaryPath, json);

            // Replace the previous file only after writing the complete level
            if (File.Exists(path))
            {
                File.Replace(temporaryPath, path, path + ".bak");
            }
            else
            {
                File.Move(temporaryPath, path);
            }

            buttonText.text = "Guardado";
            storageStatus.text = "Guardado: " + level.name;
            Debug.Log("Nivel guardado en: " + path);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            buttonText.text = "Error al guardar";
            storageStatus.text = "No se pudo guardar el nivel.";
            Debug.LogWarning(ex.Message);
        }

        savedUntil = Time.unscaledTime + 2;
    }

    public void LoadSavedLevel()
    {
        try
        {
            string path = GetSavePath();

            if (!File.Exists(path))
            {
                storageStatus.text = "No hay un nivel guardado con ese nombre.";
                return;
            }

            string json = File.ReadAllText(path);
            LevelInformation level = ReadLevel(json);

            if (!board.Load(level))
            {
                storageStatus.text = "El archivo no contiene un nivel compatible.";
                return;
            }

            firstColumn = 0;
            nameInput.text = GetLevelName();
            erasing = false;
            Refresh();

            storageStatus.text = "Cargado: " + GetLevelName();
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException)
        {
            storageStatus.text = "No se pudo cargar el nivel.";
            Debug.LogWarning(ex.Message);
        }
    }

    public static LevelInformation ReadLevel(string json)
    {
        LevelInformation level = JsonUtility.FromJson<LevelInformation>(json);

        if (level == null || level.placements == null)
        {
            return level;
        }

        // Older levels used two other pieces for the goal
        const string oldGoal = "9f3ab27cd71adbf4cb5f93b211ce7863";
        const string otherOldGoal = "115e4c8d79adf084e87e38eb9530d9a6";
        const string currentGoal = "5626ab31af943794da3553b33a437dca";

        foreach (Placement placement in level.placements)
        {
            if (placement.pieceId == oldGoal || placement.pieceId == otherOldGoal)
            {
                placement.pieceId = currentGoal;
            }
        }

        return level;
    }

    // Updating the board
    public void Refresh()
    {
        if (board == null)
        {
            InitializeModel();
        }

        if (leftArrow != null)
        {
            leftArrow.interactable = firstColumn > 0;
        }

        foreach (CreatorCell cell in cells)
        {
            RefreshCell(cell);
        }

        canvasRoot.Find("BoardFrame/Cells/GridLines").SetAsLastSibling();
        RefreshButtons();
    }

    private void RefreshCell(CreatorCell cell)
    {
        int column = firstColumn + cell.x;
        Placement placement = board.Position(column, cell.y);
        Piece piece = null;

        // A tall piece is drawn only once, starting at its bottom cell
        if (placement != null && placement.row == cell.y)
        {
            piece = board.Definition(placement);
        }

        if (piece == null)
        {
            cell.icon.texture = null;
            cell.icon.enabled = false;
        }
        else
        {
            cell.icon.texture = piece.image;
            cell.icon.enabled = true;
        }

        bool isGoal = piece != null && piece.isGoal;
        bool isCharacter = piece != null && piece.category == Category.Characters;
        bool isBlock = piece != null && piece.category == Category.Blocks;

        GoalIcon(cell.icon, isGoal);
        ShowBlockContent(cell, piece, placement);

        RectTransform frame = (RectTransform)cell.icon.transform.parent;
        ResizeFrame(frame, piece, isCharacter, isGoal);

        if (isCharacter || isGoal)
        {
            cell.transform.SetAsLastSibling();
        }

        FitIcon(cell.icon, isBlock);
        cell.background.color = new Color(0.89f, 0.94f, 0.97f);
    }

    private void ResizeFrame(RectTransform frame, Piece piece, bool isCharacter, bool isGoal)
    {
        if (isGoal)
        {
            float height = board.Height(piece);
            frame.anchorMin = new Vector2((1 - height) / 2, 0);
            frame.anchorMax = new Vector2((1 + height) / 2, height);
        }
        else if (isCharacter)
        {
            frame.anchorMin = new Vector2(-0.5f, 0);
            frame.anchorMax = new Vector2(1.5f, 2);
        }
        else
        {
            frame.anchorMin = Vector2.zero;
            frame.anchorMax = Vector2.one;
        }

        frame.offsetMin = Vector2.zero;
        frame.offsetMax = Vector2.zero;
    }

    private void FitIcon(RawImage icon, bool isBlock)
    {
        AspectRatioFitter aspect = icon.GetComponent<AspectRatioFitter>();
        aspect.enabled = !isBlock;

        if (isBlock)
        {
            // Crop the thin border so adjacent blocks touch
            icon.uvRect = new Rect(0.01f, 0.01f, 0.98f, 0.98f);
            icon.rectTransform.anchorMin = Vector2.zero;
            icon.rectTransform.anchorMax = Vector2.one;
            icon.rectTransform.offsetMin = Vector2.zero;
            icon.rectTransform.offsetMax = Vector2.zero;
        }
        else
        {
            icon.uvRect = new Rect(0, 0, 1, 1);
        }
    }

    private void RefreshButtons()
    {
        Color selectedColor = new Color(0.76f, 0.79f, 0.81f);
        Color normalColor = new Color(0.94f, 0.94f, 0.94f);

        for (int i = 0; i < cards.Count; i++)
        {
            Image background = cards[i].GetComponent<Image>();

            if (selected == pieces[i] && !erasing)
            {
                background.color = selectedColor;
            }
            else
            {
                background.color = normalColor;
            }
        }

        Image eraser = eraseButton.GetComponent<Image>();

        if (erasing)
        {
            eraser.color = selectedColor;
        }
        else
        {
            eraser.color = normalColor;
        }
    }

    private void GoalIcon(RawImage icon, bool isGoal)
    {
        if (!isGoal)
        {
            Transform existing = icon.transform.Find("Flag");

            if (existing != null)
            {
                existing.gameObject.SetActive(false);
            }

            return;
        }

        RectTransform flag = Rect("Flag", icon.transform, 0.22f, 0.61f, 0.5f, 0.9f);
        flag.gameObject.SetActive(true);

        RawImage image = GetOrAdd<RawImage>(flag);
        image.texture = goalFlagImage;
        image.raycastTarget = false;
    }

    private void ShowBlockContent(CreatorCell cell, Piece piece, Placement placement)
    {
        Transform existing = cell.icon.transform.Find("Content");
        if (piece == null || !piece.IsQuestionBlock())
        {
            if (existing != null)
            {
                existing.gameObject.SetActive(false);
            }
            return;
        }

        RectTransform background = Panel("Content", cell.icon.transform, 0.56f, 0, 1, 0.44f, new Color(1, 1, 1, 0.9f));
        background.gameObject.SetActive(true);
        RawImage icon = Icon(background, 0.04f, 0.04f, 0.96f, 0.96f);
        icon.texture = GetExtra(placement.content).image;
    }

    // Building the interface
    public void BuildUI()
    {
        InitializeModel();
        cards.Clear();

        if (canvasRoot == null)
        {
            CreateCanvas();
        }

        CreateHeader();
        CreateBoard();
        CreateCategories();
        Refresh();
    }

    private void CreateCanvas()
    {
        GameObject canvas = new GameObject("CreatorCanvas", typeof(RectTransform),
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));

        canvas.transform.SetParent(transform, false);
        canvasRoot = (RectTransform)canvas.transform;
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1600, 900);
        scaler.matchWidthOrHeight = 0.5f;
    }

    private void CreateHeader()
    {
        Color background = new Color(0.96f, 0.96f, 0.96f);
        Panel("Background", canvasRoot, 0, 0, 1, 1, background);
        RectTransform header = Panel("Header", canvasRoot, 0, 0.92f, 1, 1, background);

        RectTransform field = Panel("LevelName", header, 0.02f, 0.18f, 0.45f, 0.82f, Color.white);
        field.GetComponent<Image>().raycastTarget = true;

        RectTransform textArea = Rect("Text Area", field, 0.035f, 0.08f, 0.965f, 0.92f);
        TextMeshProUGUI label = Label("Text", textArea, 0, 0, 1, 1, "juego1", 26);

        nameInput = GetOrAdd<TMP_InputField>(field);
        nameInput.textViewport = textArea;
        nameInput.textComponent = label;
        nameInput.fontAsset = font;
        nameInput.characterLimit = 50;
        nameInput.lineType = TMP_InputField.LineType.SingleLine;
        nameInput.text = "juego1";

        saveButton = Button("Save", header, 0.85f, 0.18f, 0.98f, 0.82f, "Guardar");
    }

    private Button CreateArrow(Transform header, string name, float left, bool pointsLeft)
    {
        Button button = Button(name, header, left, 0.36f, left + 0.09f, 0.94f, null);
        RectTransform icon = Rect("Arrow", button.transform, 0.08f, 0.14f, 0.92f, 0.86f);
        CreatorArrow arrow = icon.gameObject.AddComponent<CreatorArrow>();
        arrow.color = new Color32(24, 114, 175, 255);
        arrow.raycastTarget = false;
        button.targetGraphic = arrow;

        int step = ScrollStep;

        if (pointsLeft)
        {
            icon.localRotation = Quaternion.Euler(0, 0, 180);
            step = -ScrollStep;
        }

        button.onClick.AddListener(() => ScrollBoard(step));
        return button;
    }

    private void EnsureStorageUI()
    {
        Transform header = canvasRoot.Find("Header");
        Rect("LevelName", header, 0.02f, 0.36f, 0.45f, 0.94f);
        Rect("Save", header, 0.85f, 0.36f, 0.98f, 0.94f);
        Button load = Button("Load", header, 0.47f, 0.36f, 0.62f, 0.94f, "Cargar");
        leftArrow = CreateArrow(header, "ScrollLeft", 0.64f, true);
        CreateArrow(header, "ScrollRight", 0.74f, false);
        storageStatus = Label("StorageStatus", header, 0.02f, 0.01f, 0.62f, 0.32f,
            "Escribe el nombre del nivel para guardarlo o cargarlo.", 16);
        load.onClick.RemoveListener(LoadSavedLevel);
        load.onClick.AddListener(LoadSavedLevel);
    }

    private void CreateBoard()
    {
        Color border = new Color(0.70f, 0.77f, 0.81f);
        RectTransform frame = Panel("BoardFrame", canvasRoot, 0, 0.23f, 1, 0.92f, border);
        RectTransform grid = Rect("Cells", frame, 0, 0, 1, 1);
        AspectRatioFitter oldAspect = grid.GetComponent<AspectRatioFitter>();

        if (oldAspect != null)
        {
            DestroyImmediate(oldAspect);
        }

        EnsureGridLines();
    }

    public void EnsureGridLines()
    {
        Transform grid = canvasRoot.Find("BoardFrame/Cells");
        CreatorBoardLayout layout = GetOrAdd<CreatorBoardLayout>(grid.parent);
        layout.Apply();

        RemoveUnusedCells(grid);
        cells.Clear();

        for (int y = 0; y < CreatorBoard.Rows; y++)
        {
            for (int x = 0; x < CreatorBoard.Columns; x++)
            {
                CreateCell(grid, x, y);
            }
        }

        AspectRatioFitter aspect = GetOrAdd<AspectRatioFitter>(grid);
        aspect.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        aspect.aspectRatio = CreatorBoard.Columns / (float)CreatorBoard.Rows;

        RectTransform overlay = Rect("GridLines", grid, 0, 0, 1, 1);
        CreatorGridLines lines = GetOrAdd<CreatorGridLines>(overlay);
        lines.color = new Color(0.59f, 0.69f, 0.75f, 1);
        lines.raycastTarget = false;
        overlay.SetAsLastSibling();
    }

    private void RemoveUnusedCells(Transform grid)
    {
        foreach (CreatorCell cell in grid.GetComponentsInChildren<CreatorCell>(true))
        {
            if (cell.x >= CreatorBoard.Columns || cell.y >= CreatorBoard.Rows)
            {
                cell.gameObject.SetActive(false);

                if (Application.isPlaying)
                {
                    Destroy(cell.gameObject);
                }
                else
                {
                    DestroyImmediate(cell.gameObject);
                }
            }
        }
    }

    private void CreateCell(Transform grid, int x, int y)
    {
        string cellName = "Cell_" + x + "_" + y;
        float left = x / (float)CreatorBoard.Columns;
        float right = (x + 1) / (float)CreatorBoard.Columns;
        float bottom = y / (float)CreatorBoard.Rows;
        float top = (y + 1) / (float)CreatorBoard.Rows;

        Color background = new Color(0.89f, 0.94f, 0.97f);
        RectTransform rect = Panel(cellName, grid, left, bottom, right, top, background);

        CreatorCell cell = GetOrAdd<CreatorCell>(rect);
        cell.screen = this;
        cell.x = x;
        cell.y = y;
        cell.background = rect.GetComponent<Image>();
        cell.background.raycastTarget = true;
        cell.icon = Icon(rect, 0, 0, 1, 1);

        cells.Add(cell);
    }

    private void CreateCategories()
    {
        string[] titles = { "PERSONAJES", "BLOQUES", "ENEMIGOS", "EXTRAS" };

        for (int i = 0; i < titles.Length; i++)
        {
            float left = i * 0.25f + 0.008f;
            float right = (i + 1) * 0.25f - 0.008f;

            RectTransform panel = Panel(titles[i], canvasRoot, left, 0.015f, right, 0.215f, Color.white);
            Label("Heading", panel, 0.05f, 0.73f, 0.95f, 0.95f, titles[i], 20);
            CreateCards(panel, (Category)i);
        }
    }

    private void RefreshCategory(string panelName, Category category)
    {
        Transform panel = canvasRoot.Find(panelName);

        // Rebuild the buttons in the same order as the catalog
        for (int i = cards.Count - 1; i >= 0; i--)
        {
            if (cards[i].transform.parent == panel)
            {
                cards.RemoveAt(i);
            }
        }

        foreach (Transform child in panel)
        {
            if (child.name.StartsWith("Piece_"))
            {
                child.gameObject.SetActive(false);
            }
        }

        CreateCards(panel, category);
    }

    private void CreateCards(Transform panel, Category category)
    {
        List<Piece> group = new List<Piece>();

        foreach (Piece piece in pieces)
        {
            if (piece.category == category)
            {
                group.Add(piece);
            }
        }

        int slots = group.Count;

        if (category == Category.Blocks)
        {
            slots++; // Leave space for the eraser
        }

        for (int i = 0; i < group.Count; i++)
        {
            Piece piece = group[i];
            float width = 0.90f / slots;
            float left = 0.05f + i * width;
            float right = left + width - 0.015f;

            Button card = Button("Piece_" + i, panel, left, 0.08f, right, 0.66f, null);
            card.gameObject.SetActive(true);

            RawImage image = Icon((RectTransform)card.transform, 0.04f, 0.04f, 0.96f, 0.96f);
            image.texture = piece.image;

            if (category == Category.Extras)
            {
                GoalIcon(image, piece.isGoal);

                if (piece.is_containable)
                {
                    CreatorExtraDrag drag = GetOrAdd<CreatorExtraDrag>(card.transform);
                    drag.Piece = piece;
                }
            }

            cards.Add(card);
        }

        if (category == Category.Blocks)
        {
            float eraserLeft = 0.05f + group.Count * 0.90f / slots;
            CreateEraser(panel, eraserLeft);
        }
    }

    private void CreateEraser(Transform panel, float left)
    {
        eraseButton = Button("Erase", panel, left, 0.08f, 0.935f, 0.66f, null);

        Color border = new Color(0.70f, 0.77f, 0.81f);
        Color background = new Color(0.89f, 0.94f, 0.97f);
        RectTransform empty = Panel("Empty", eraseButton.transform, 0.23f, 0.23f, 0.77f, 0.77f, border);
        Panel("Inside", empty, 0.04f, 0.04f, 0.96f, 0.96f, background);
    }

    // Reuse components that are already saved in the scene
    private static T GetOrAdd<T>(Transform target) where T : Component
    {
        T component = target.GetComponent<T>();

        if (component == null)
        {
            component = target.gameObject.AddComponent<T>();
        }

        return component;
    }

    private static RectTransform Rect(string name, Transform parent,
        float left, float bottom, float right, float top)
    {
        Transform existing = parent.Find(name);
        RectTransform rect;

        if (existing == null)
        {
            GameObject child = new GameObject(name, typeof(RectTransform));
            rect = (RectTransform)child.transform;
            rect.SetParent(parent, false);
        }
        else
        {
            rect = (RectTransform)existing;
        }

        rect.anchorMin = new Vector2(left, bottom);
        rect.anchorMax = new Vector2(right, top);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        return rect;
    }

    private static RectTransform Panel(string name, Transform parent,
        float left, float bottom, float right, float top, Color color)
    {
        RectTransform rect = Rect(name, parent, left, bottom, right, top);
        Image image = GetOrAdd<Image>(rect);
        image.color = color;
        image.raycastTarget = false;

        return rect;
    }

    private TextMeshProUGUI Label(string name, Transform parent,
        float left, float bottom, float right, float top, string text, float size)
    {
        RectTransform rect = Rect(name, parent, left, bottom, right, top);
        TextMeshProUGUI label = GetOrAdd<TextMeshProUGUI>(rect);

        label.font = font;
        label.text = text;
        label.fontSize = size;
        label.color = new Color(0.14f, 0.14f, 0.14f);
        label.raycastTarget = false;
        label.alignment = TextAlignmentOptions.MidlineLeft;
        label.textWrappingMode = TextWrappingModes.NoWrap;

        return label;
    }

    private Button Button(string name, Transform parent,
        float left, float bottom, float right, float top, string text)
    {
        Color background = new Color(0.88f, 0.88f, 0.88f);
        RectTransform rect = Panel(name, parent, left, bottom, right, top, background);
        Image image = rect.GetComponent<Image>();
        image.raycastTarget = true;

        Button button = GetOrAdd<Button>(rect);
        button.targetGraphic = image;

        Navigation navigation = button.navigation;
        navigation.mode = Navigation.Mode.None;
        button.navigation = navigation;

        if (text != null)
        {
            TextMeshProUGUI label = Label("Label", rect, 0, 0, 1, 1, text, 22);
            label.alignment = TextAlignmentOptions.Center;
        }

        return button;
    }

    private static RawImage Icon(RectTransform parent, float left, float bottom, float right, float top)
    {
        RectTransform frame = Rect("IconFrame", parent, left, bottom, right, top);
        RectTransform rect = Rect("Icon", frame, 0, 0, 1, 1);

        RawImage icon = GetOrAdd<RawImage>(rect);
        icon.raycastTarget = false;

        AspectRatioFitter aspect = GetOrAdd<AspectRatioFitter>(rect);
        aspect.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        aspect.aspectRatio = 1;

        return icon;
    }
}

