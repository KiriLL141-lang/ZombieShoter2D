using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject[] _zombies;
    [SerializeField] private Transform[] _points;
    [SerializeField] private float _spawnRate;
    [SerializeField] private PlayerControler _player;
    [SerializeField] private GameObject _winPanel;

    private int _count;
    private int _enemis;
    private TMP_Text _enemyText;

    public static System.Action action;

    public void GetCount(TMP_Text text)
    {
        _count = System.Convert.ToInt16(text.text);
        _enemis = _count;
        _enemyText = text;
        InvokeRepeating(nameof(Spawn), 0, _spawnRate);
    }
 
    void Start()
    {
        action += DeadOn;
    }

    private void Spawn()
    {
        if (_count > 0)
        {
            GameObject enemy = Instantiate(_zombies[Random.Range(0, _zombies.Length)],
                 _points[Random.Range(0, _points.Length)].position, Quaternion.identity);
            enemy.GetComponent<Enemy>().SetPlayer(_player);
            _count--;
        }
    }

    private void DeadOn()
    {
        _enemis--;
        _enemyText.text = _enemis.ToString();

        if (_enemis == 0 && _count == 0)
        {
            _winPanel.SetActive(true);
            Time.timeScale = 0;
        }
    }
}
