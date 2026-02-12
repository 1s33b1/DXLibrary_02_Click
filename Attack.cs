using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 攻撃に関するスクリプト
/// </summary>
public class Attack : MonoBehaviour
{
    [SerializeField] private Collider _attackCollider;//攻撃するときのコライダー
    [SerializeField] private CharaMove _charaMove;
    [SerializeField] private float _attackPower = 10f; // 通常攻撃の与えるダメージ
    [SerializeField] private float _specialMovePower = 100f; // 必殺技の与えるダメージ
    [SerializeField] private AudioSource _audioSource; // オーディオソース
    [SerializeField] private AudioClip _attackSound; // 攻撃がヒットしたときの音
    [SerializeField] private AudioClip _specialMoveSound; // 必殺技の音声
    [SerializeField] private GameObject _specialMoveCollide; // 必殺技の際に使用するコライダー
    [SerializeField] private ParticleSystem _specialAttackParticle; // 必殺技の際に使用するパーティクル

    private void Start()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    public void MobAttackStart()//攻撃開始時の処理
    {
        //攻撃開始処理を遅延実行
        //StartCoroutine(AttackDelayCoroutine(_attackDelayTime));
        //Debug.Log("攻撃実行");
        _attackCollider.enabled = true;//攻撃コライダーをアクティブにする
    }

    // テスト用メソッド
    public void TestEvent() { Debug.Log("イベントが動きました！"); }

    //コンボ攻撃なしの攻撃終了メソッド
    public void MobAttackEnd()
    {
        //Debug.Log("<単発攻撃終了>");
        _attackCollider.enabled = false;// 攻撃コライダーを非アクティブにする
        _charaMove._isAttacking = false;
    }

    public void SpecialAttackStart()
    {
        _specialMoveCollide.SetActive(true); // オブジェクトを表示する
        _specialAttackParticle.Play();
        Debug.Log("パーティクルを表示");
        _specialAttackParticle.transform.position = _specialMoveCollide.transform.position;
        _charaMove._isAttacking = true;
    }

    public void SpecialAttackEnd()
    {
        _specialMoveCollide.SetActive(false); // オブジェクトを非表示にする
        _charaMove._isBurn = false; // 必殺技が終了するのでフラグを降ろす
        _charaMove._isAttacking = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            Debug.Log($"Enemytagがついている{other.name}に当たった");

            // 当たったコライダーにEnemyStatusコンポーネントを探してダメージを与える
            EnemyStatus status = other.GetComponentInParent<EnemyStatus>();

            if (status == null) return; // statusがなければ以下の処理を行わない

            if(_specialMoveCollide.activeSelf)
            {
                Debug.Log("必殺技ヒット");
                status.Damage_Calc(_specialMovePower);

                _audioSource.PlayOneShot(_specialMoveSound);
                Debug.Log("必殺音声を再生します");
            }
            else
            {
                Debug.Log("通常攻撃ヒット");
                status.Damage_Calc(_attackPower);

                _audioSource.PlayOneShot(_attackSound);
            }
        }
    }
}

