using System.Threading;
using TMPro;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    GameObject visuals;
    [SerializeField] GameObject armsVisuals;
    Animator animator;
    [SerializeField] Transform straightShootPoint;
    [SerializeField] Transform upShootPoint;
    [SerializeField] Transform downShootPoint;
    [SerializeField] WeaponSO weaponEquiped;
    TextMeshProUGUI ammoText;
    [SerializeField] WeaponSO gun;
    float attackTimer;
    bool isShooting;
    [SerializeField] float attackTimerMax = 0.5f;
    PlayerController inputActions;
    PlayerMovement playerMovement;
    int ammo;
    private bool canMove=true;

    private void Awake()
    {
        ammoText = GameObject.Find("AmmoText").GetComponent<TextMeshProUGUI>();
        SwitchWeapon(gun);
        playerMovement = GetComponentInParent<PlayerMovement>();
        inputActions = new PlayerController();
        inputActions.Player.Shoot.started += _ => StartShooting();
        inputActions.Player.Shoot.canceled += _ => StopShooting();
    }
    private void Start()
    {
        attackTimer = attackTimerMax;
    }
    private void Update()
    {
        Shoot();
    }
    void StartShooting()
    {
        if (!canMove) return;
        isShooting = true;
    }
    void StopShooting()
    {
        isShooting = false;
    }
    void Shoot()
    {
        if (FindObjectOfType<InGameUI>().GameIsPaused()) return;
        if (!isShooting) return;
        attackTimer -= Time.deltaTime;
        if (attackTimer <= 0)
        {
            if (playerMovement.GetHeadPosition() == PlayerMovement.HeadPosition.lookStraight)
            {
                animator.SetTrigger("ShootStraight");
                if (playerMovement.transform.localScale.x == 1)
                    InstatiateBullett(0, straightShootPoint);
                else if (playerMovement.transform.localScale.x == -1)
                    InstatiateBullett(180, straightShootPoint);
            }
            else if (playerMovement.GetHeadPosition() == PlayerMovement.HeadPosition.lookDown)
            {
                animator.SetTrigger("ShootDown");
                InstatiateBullett(270, downShootPoint);
            }
            else if (playerMovement.GetHeadPosition() == PlayerMovement.HeadPosition.lookUp)
            {
                animator.SetTrigger("ShootUp");
                InstatiateBullett(90, upShootPoint);
            }
            attackTimer = weaponEquiped.weaponCooldown;
        }
    }

    void InstatiateBullett(float dir, Transform transform)
    {
        AudioManager.Instance.PlayShoot(transform.position);
        Transform bullet = Instantiate(weaponEquiped.bulletPrefab, transform.position, Quaternion.identity);
        Bullet gunBullet = bullet.GetComponent<Bullet>();
        gunBullet.SetDirection(dir);
        if (weaponEquiped.hasInfiniteAmmo)
        {
            ammoText.text = "Ammo: INFINITE";
        }
        else
        {
            ammo--;
            ammoText.text = "Ammo: " + ammo.ToString();
            if (ammo <= 0)
                SwitchWeapon(gun);
        }
    }
    public void SwitchWeapon(WeaponSO weaponSO)
    {
        weaponEquiped = weaponSO;
        Transform child = armsVisuals.transform.GetChild(0);
        child.gameObject.SetActive(false);
        visuals = Instantiate(weaponEquiped.weaponVisuals, armsVisuals.transform.position, Quaternion.identity);
        if (GetComponentInParent<PlayerMovement>().transform.localScale.x == -1)
            visuals.transform.localScale = new Vector3(-1, 1, 1);
        visuals.transform.SetParent(armsVisuals.transform);
        animator = GetComponentInChildren<Animator>();
        if (!weaponEquiped.hasInfiniteAmmo)
        {
            ammo = weaponSO.ammo;
            ammoText.text = "Ammo: " + ammo.ToString();
        }
        else
        {
            ammoText.text = "Ammo: INFINITE";
        }
        Destroy(child.gameObject);
    }
    private void OnEnable()
    {
        inputActions.Enable();
    }
    private void OnDestroy()
    {
        inputActions.Dispose();
    }
    public Animator GetAnimator()
    {
        return animator;
    }
    public void SetCanMove(bool enable) => canMove = enable;

}
