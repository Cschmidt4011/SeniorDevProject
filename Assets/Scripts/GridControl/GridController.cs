using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using System;
using Unity.VisualScripting;

public class GridController : MonoBehaviour 
{
    public GameObject objectToPlace;

    private GridData grid;
    private GridData gridClone;
    public FloodFill floodFill;
    public UnitDictionary units;
    private UnitDictionary UnitClone;
    private EnemyAI enemyAI;
    public TurnController turnController;
    private ObjectiveController objective;
    public bool GameOver => objective.currenState != ObjectiveController.GameState.Ongoing;


    [Header("Ongoing Display")]
    [SerializeField] private TMP_Text TurnDisplay;
    [SerializeField] private TMP_Text ObjectiveDisplay;
    [SerializeField] private ObjectiveController.ObjectiveType objectiveType = ObjectiveController.ObjectiveType.protect;
    [SerializeField] private int turnGoal = 5;
    [SerializeField] private int structureHealth = 4; // King HP for this level

    // End-of-game screens. Win/Lose start hidden; Ongoing is the in-game UI that gets hidden when the game ends.
    [Header("Win/Lose State")]
    [SerializeField] private GameObject winObject;
    [SerializeField] private GameObject loseObject;
    [SerializeField] private GameObject ongoingObject;

    [Header("Audio Setup")]

    [SerializeField] private AudioSource audioSource; 
    [SerializeField] private AudioClip resetClip;
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip damageClip;
    [SerializeField] private AudioClip selectClip;   // same click as the menu buttons
    [SerializeField] private AudioClip gameOverClip;
    [SerializeField] private AudioClip deathClip; 
    private ObjectiveController.GameState lastShownState = ObjectiveController.GameState.Ongoing;


    public float gridSize = 1f;
    public int gridWidth = 8;
    public int gridHeight = 8;
    public LayerMask groundMask = ~0;

    [SerializeField] private float enemyStepDelay = 0.5f;
    private bool enemyTurnRunning;

    [System.Serializable] public struct PlayerSpawn { public Vector2Int pos; public PlayerType type; }
    [System.Serializable] public struct EnemySpawn  { public Vector2Int pos; public EnemyType type; }

    [Header("Level Setup")]
    [SerializeField] PlayerSpawn[] players;
    [SerializeField] EnemySpawn[] enemies;
    [SerializeField] Vector2Int[] structures;
    [SerializeField] Vector2Int[] walls;

    [Header("Prefabs and Such")]
    public GameObject groundPrefab;
    public GameObject wallPrefab;
    public GameObject playerPrefab;
    public GameObject shooterPrefab; // Optional, falls back to playerPrefab if left empty.
    public GameObject enemyPrefab; // Fallback for any enemy type whose prefab below is left empty.
    public GameObject thwarterPrefab;
    public GameObject constrainerPrefab;
    public GameObject brokerPrefab;
    public GameObject structureprefab;

    [Header("Highlight Materials")]

    public Material moveColor;
    public Material enemyColor;
    public Material threatColor;
    public Material moveThreatColor;

    private Unit selectedUnit;
    public GameObject Highlights;
    GameObject[,] highlightObjects, AttackInd;
    public Transform highlightRoot;
    private Dictionary<int, UnitView> UnitViews = new Dictionary<int, UnitView>();
    private Dictionary<Vector2Int, int> reachable = new Dictionary<Vector2Int, int>();
    private HashSet<Vector2Int> threatened = new HashSet<Vector2Int>();
    private Vector2Int hoveredTile;
    private bool hasValidHover;

    private bool SnapShotTaken;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        objective = new ObjectiveController(turnGoal, structures.Length, objectiveType);
        if (ObjectiveDisplay != null) ObjectiveDisplay.text = objective.Description;

        grid = new GridData(gridWidth, gridHeight);
        floodFill = new FloodFill(grid);
        units = new UnitDictionary(grid);
        turnController = new TurnController();

        enemyAI = new EnemyAI(grid, floodFill, units);
        BuildLevel();
        HighlightFoundations();
        // Plan once up front so turn 1 has threats to show; enemies carry these out at the end of turn 1.
        enemyAI.PlanEnemyTurn();
        RefreshHighlights();
        ShowGameState();


    }

    // Update is called once per frame
    void Update()
    {

        TurnDisplay.text = "Turn:" + Mathf.Min(turnController.TurnNumber, objective.Goal) + "/" + objective.Goal;
        CheckPosition();

        if (PauseMenu.IsPaused) return;   // no board clicks while the pause menu is up
        if(!turnController.IsPlayerTurn) return;
        if (GameOver) return;
        if(!SnapShotTaken)
        {
            TakeSnapShot();
            SnapShotTaken = true;
        }


        if (hasValidHover && Mouse.current.leftButton.wasPressedThisFrame
            && !EventSystem.current.IsPointerOverGameObject())
        {
            int occupant = grid.Get(hoveredTile).occupantID;
            Debug.Log(occupant);
           
            //If we have a Unit already selected and it matches the last click again, deselect the unit.
            if(selectedUnit != null && occupant == selectedUnit.Id)
            {
                Debug.Log("Prev on Unit");
                Deselect();
                return;
            }


            //Check if can Attack Enemy
            if(selectedUnit != null && !selectedUnit.IsEnemy && occupant != 0 && units.GetUnit(occupant).IsEnemy)
            {
                if(!selectedUnit.AttackComplete)
                {
                    if (PlayerAttacks.GetTargets(selectedUnit, grid, units).Contains(hoveredTile))
                    {
                        Debug.Log("Hit");
                        units.AttackUnit(selectedUnit.Id, occupant);
                        selectedUnit.CompleteAttack(true);

                        Unit victim = units.GetUnit(occupant);
                        if (!victim.IsDead)
                        {
                                // Always push exactly 1 tile, even for ranged hits.
                                Vector2Int delta = victim.Position - selectedUnit.Position;
                                Vector2Int dir = new Vector2Int(Math.Sign(delta.x), Math.Sign(delta.y));
                                if (units.PushUnit(occupant, dir))
                                    enemyAI.OnUnitPushed(victim, grid);

                        }
                        
                        foreach (Unit u in new List<Unit>(units.GetAll))
                        {
                            if (u.IsDead) units.RemoveUnit(u.Id);
                        }


                        UpdateVisuals();

                        // Killing the last enemy wins right away, no need to wait for the enemy turn.
                        objective.SurviveCheck(turnController, units);
                        if (GameOver)
                        {
                            Deselect();   // clears the selection and refreshes highlights
                            ShowGameState();
                            return;
                        }

                    }

                    Deselect();
                    return;
                }    

            }

            //Validates that the reachable dictionary (Set every update by a click on a non empty tile) has the tile we are looking at. If it does it is a valid move.
            //Another check to check the tag on whether it is an Ally or Enemy will be added here.
            if(selectedUnit != null && reachable.ContainsKey(hoveredTile))
            {
                if(selectedUnit.IsEnemy)
                {
                    return;
                }
                Debug.Log("MOOOOOVE");
                if(!units.GetUnit(selectedUnit.Id).MoveComplete && units.MoveUnit(selectedUnit.Id, hoveredTile))
                {
                    Debug.Log("Moved");
                    UnitViews[selectedUnit.Id].SlideTo(CellToWorld(hoveredTile));

                }
                if(occupant == 0)
                {
                    Deselect();
                    return;
                }
                Deselect();
                return;
            }
            if(occupant != 0 && !units.GetUnit(occupant).IsStructure)
            {
                Debug.Log("Building");
                selectedUnit = units.GetUnit(occupant);
                reachable = floodFill.GetReachable(selectedUnit.Position, selectedUnit.MoveRange);
                if (selectClip != null) audioSource.PlayOneShot(selectClip);
                RefreshHighlights();
                return;
            }

            Deselect();
        }
        
    }

    void TakeSnapShot()
    {
        gridClone = grid.Clone();
        UnitClone = units.Clone();
        enemyAI.SavePlans();
    }

    public void ResetTurn()
    {
        if (GameOver || !turnController.IsPlayerTurn) return;
        audioSource.PlayOneShot(resetClip);
        grid.CopyBack(gridClone);
        units.CopyBack(UnitClone);
        enemyAI.RestorePlans();
        Deselect();

        foreach(Unit u in units.GetAll)
        {
            UnitViews[u.Id].Revive();
            UnitViews[u.Id].ResetTo(u, CellToWorld(u.Position));
        }
        Debug.Log("Reseting");
        SnapShotTaken = false;

    } 

    public void EndPlayerTurn()
    {
        if (GameOver || enemyTurnRunning) return;
        foreach(Unit unit in units.GetAll)
            if (!unit.IsEnemy) units.ResetActions(unit.Id);
        Deselect();
        turnController.EndPlayerTurn();
        StartCoroutine(EnemyTurnRoutine());
    }

    IEnumerator EnemyTurnRoutine()
    {
        enemyTurnRunning = true;
        yield return enemyAI.EnactEnemyTurn(enemyStepDelay, UpdateVisuals);

        UpdateVisuals();
        turnController.EndEnemyTurn();
        objective.SurviveCheck(turnController, units);
        RefreshHighlights();
        enemyTurnRunning = false;

        if (GameOver)
        {
            ShowGameState();
            yield break;
        }

        TakeSnapShot();
        

    }

    /// <summary>
    /// Turns the win, lose and ongoing objects on or off to match the objective's current state.
    /// Any of the three can be left empty in the Inspector.
    /// </summary>
    private void ShowGameState()
    {
        var state = objective.currenState;
        if (winObject != null) winObject.SetActive(state == ObjectiveController.GameState.Won);
        if (loseObject != null) loseObject.SetActive(state == ObjectiveController.GameState.Lost);
        if (ongoingObject != null) ongoingObject.SetActive(state == ObjectiveController.GameState.Ongoing);

        // Only play on the change into Won/Lost, so repeat calls don't replay it.
        if (state != lastShownState && state != ObjectiveController.GameState.Ongoing && gameOverClip != null)
            audioSource.PlayOneShot(gameOverClip);
        lastShownState = state;
    }

    private void UpdateVisuals()
    {
        var alive = new HashSet<int>();
        bool anyHurt = false;

        foreach(Unit u in units.GetAll)
        {
            if(u.IsDead) continue;
            alive.Add(u.Id);
            UnitViews[u.Id].Revive();
            anyHurt |= UnitViews[u.Id].Show(u, CellToWorld(u.Position));
        }

        bool anyDied = false;
        foreach (var pair in UnitViews)
        {
            if (!alive.Contains(pair.Key)) anyDied |= pair.Value.Die();
        }
        if (anyHurt) audioSource.PlayOneShot(damageClip);
        if (anyDied && deathClip != null) audioSource.PlayOneShot(deathClip);

    }

    /// <summary>
    /// Handles the spawning of units at designated positions and rotations. Since both the GridData and the UnitDictionary needs to be in sync, it is easier to just instantiate them in the code rather than having them already prepared in the level.
    /// </summary>
    void BuildLevel()
    {
        foreach (var w in walls)
        {
            grid.Set(w, new Tile { terrain = Terrain.Wall });
            Instantiate(wallPrefab, CellToWorld(w), Quaternion.identity);
        }

        foreach (var p in players)
            Spawn(PlayerUnit(p.pos, p.type), PlayerPrefabFor(p.type));

        foreach (var e in enemies)
            Spawn(EasyUnit(e.pos, e.type), EnemyPrefabFor(e.type));

        foreach (var cell in structures)
            Spawn(new Unit(cell, 0, 0, 0, structureHealth, false, EnemyType.None, true), structureprefab);
    }

    void Spawn(Unit unit, GameObject prefab)
    {
        units.AddUnit(unit);
        GameObject obj = Instantiate(prefab, CellToWorld(unit.Position), Quaternion.identity);
        UnitViews[unit.Id] = obj.GetComponent<UnitView>();
        UnitViews[unit.Id].Setup(unit);
    }

    /// <summary>
    /// By laying down 1x1 planes over each tile, We start them as Inactive, we can just set each individual tile active at any time for the player to see potential moves.
    /// </summary>
    void HighlightFoundations()
    {
        highlightObjects = new GameObject[gridWidth, gridHeight];
        AttackInd = new GameObject[gridWidth, gridHeight];
        highlightRoot = new GameObject("HighlightRoot").transform;

        for(int x = 0; x < gridWidth; x++)
        {
            for(int y = 0; y < gridHeight; y++)
            {
                highlightObjects[x,y] = Instantiate(Highlights, 
                CellToWorld(new Vector2Int(x, y)) + Vector3.up * 0.02f, 
                    Quaternion.identity, 
                    highlightRoot);
                AttackInd[x,y] = highlightObjects[x,y].transform.Find("Canvas").gameObject;

                highlightObjects[x,y].SetActive(false);
                AttackInd[x,y].SetActive(false);
            }
        }
        
    }

    /// <summary>
    /// Marks only the tiles each enemy's current plan will actually attack.
    /// Tracking: the target unit's tile, but only if the enemy can move within attack range of it.
    /// Locked: exactly the plan's tiles (attacker position + each offset).
    /// Containing: the absolute tiles locked in when the plan was made (plan.TargetTiles).
    /// THIS IS CALLED BEFORE REFRESHHIGHLIGHTS
    /// /// </summary>
    void ComputeThreatened()
    {
        threatened.Clear();

        foreach (EnemyPlan plan in enemyAI.Plans)
        {
            if (!units.TryGetUnit(plan.AttackerID, out Unit enemy) || enemy.IsDead) continue;

            switch (plan.mode)
            {
                case GamePlan.Tracking:
                    if (units.TryGetUnit(plan.TargetID, out Unit target) && !target.IsDead
                        && CanReachToAttack(enemy, target.Position))
                    {
                        threatened.Add(target.Position);
                    }
                    break;

                case GamePlan.Locked:
                    foreach (Vector2Int offset in plan.Offsets)
                    {
                        Vector2Int cell = enemy.Position + offset;
                        if (grid.InBounds(cell)) threatened.Add(cell);
                    }
                    break;
                case GamePlan.Containing:
                    foreach (Vector2Int cell in plan.TargetTiles)
                    {
                        if (grid.InBounds(cell)) threatened.Add(cell);
                    }
                    break;
            }
        }
    }

    // True if the enemy can move to some tile within its attack range of targetCell this turn.
    bool CanReachToAttack(Unit enemy, Vector2Int targetCell)
    {
        foreach (Vector2Int standTile in floodFill.GetReachable(enemy.Position, enemy.MoveRange).Keys)
        {
            int dist = Mathf.Abs(standTile.x - targetCell.x) + Mathf.Abs(standTile.y - targetCell.y);
            if (dist <= enemy.AttackRange) return true;
        }
        return false;
    }

    /// <summary>
    /// Works out each tile's state, then picks ONE material for it by priority:
    /// attackable enemy > reachable + threatened > threatened > reachable.
    /// Call this whenever the selection, unit positions, or turn changes.
    /// </summary>
    void RefreshHighlights()
    {
        ComputeThreatened();

        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                var cell = new Vector2Int(x, y);
                var obj = highlightObjects[x, y];
                var attackIcon = AttackInd[x,y];

                bool reach = reachable.TryGetValue(cell, out int steps);
                bool threat = threatened.Contains(cell);
                bool attack = IsAttackable(cell);

                attackIcon.SetActive(threat);

                if (!reach && !threat && !attack)
                {
                    obj.SetActive(false);
                    continue;
                }

                Material mat;
                if (attack)
                    mat = enemyColor;
                else if (reach && threat)
                {
                    mat = moveThreatColor;
                }
                else if (threat)
                {
                    mat = threatColor;
                }
                else
                    mat = moveColor;

                obj.GetComponent<Renderer>().sharedMaterial = mat;
                obj.SetActive(true);
            }
        }
    }

    // True if the tile holds an enemy the selected unit can attack from where it stands.
    bool IsAttackable(Vector2Int cell)
    {
        if (selectedUnit == null || selectedUnit.IsEnemy || selectedUnit.AttackComplete) return false;

        return PlayerAttacks.GetTargets(selectedUnit, grid, units).Contains(cell);
    }

    void Deselect()
    {
        selectedUnit = null;
        reachable.Clear();
        RefreshHighlights();
    }


    Vector2Int WorldToCell(Vector3 p) =>
        new Vector2Int(Mathf.RoundToInt(p.x / gridSize), Mathf.RoundToInt(p.z / gridSize));

    Vector3 CellToWorld(Vector2Int c) =>
        new Vector3(c.x * gridSize, 0f, c.y * gridSize);

    
    void CheckPosition()
    {
        //Likely will have to be updatedf to include a check for if the raycast is pointing towards an object rather than just the position
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        
        hasValidHover = false;
        if (!Physics.Raycast(ray, out RaycastHit hit, 1000f, groundMask)) return;


        Vector2Int cell = WorldToCell(hit.point);
        if (!grid.InBounds(cell)) return;

        hoveredTile = cell;
        hasValidHover = true;

    }


    // Stats: position, move, attack range, damage, max health.
    private Unit PlayerUnit(Vector2Int position, PlayerType playerType)
    {
        switch (playerType)
        {
            case PlayerType.Shooter: return new Unit(position, 2, 4, 1, 2, false, EnemyType.None, false, playerType);
            default: return new Unit(position, 3, 1, 1, 3, false, EnemyType.None, false, playerType);
        }
    }

    // Picks the prefab for a player type. Falls back to playerPrefab if that type's slot is empty.
    private GameObject PlayerPrefabFor(PlayerType playerType)
    {
        if (playerType == PlayerType.Shooter && shooterPrefab != null) return shooterPrefab;
        return playerPrefab;
    }

    // Picks the prefab for an enemy type. Falls back to enemyPrefab if that type's slot is empty.
    private GameObject EnemyPrefabFor(EnemyType enemyType)
    {
        GameObject prefab = null;
        switch (enemyType)
        {
            case EnemyType.Thwarter: prefab = thwarterPrefab; break;
            case EnemyType.Constrainer: prefab = constrainerPrefab; break;
            case EnemyType.Broker: prefab = brokerPrefab; break;
        }
        return prefab != null ? prefab : enemyPrefab;
    }

    private Unit EasyUnit(Vector2Int position, EnemyType enemyType)
    {
        switch (enemyType)
        {
            case EnemyType.Thwarter: return new Unit(position, 2, 1, 1, 3, true, enemyType);
            case EnemyType.Constrainer: return new Unit(position, 1, 5, 2, 2, true, enemyType);
            case EnemyType.Broker: return new Unit(position, 2, 3, 1, 3, true, enemyType);
            default: return new Unit(position, 3, 1, 1, 2, true, enemyType);
        }
    }

}
