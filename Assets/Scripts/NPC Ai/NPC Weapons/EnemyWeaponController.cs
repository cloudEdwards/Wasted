using UnityEngine;

namespace cowsins
{
    public class EnemyWeaponController : WeaponController
    {
        [Header("Enemy Weapon Settings")]
        public Transform weaponHoldPoint; // Where the enemy holds the weapon
        public Transform enemyAimPoint; // Point from where the enemy "aims"

        private void Start()
        {
            // Remove player-specific references
            mainCamera = null;
            cameraPivot = null;
        }

        public void EquipWeapon(Weapon_SO weaponData)
        {
            if (weaponData == null) return;

            // Instantiate weapon for the enemy
            InstantiateEnemyWeapon(weaponData);
        }

        private void InstantiateEnemyWeapon(Weapon_SO weaponData)
        {
            // Instantiate the weapon and attach it to the enemy
            GameObject weaponObj = Instantiate(weaponData.weaponObject, weaponHoldPoint);
            weaponObj.transform.localPosition = Vector3.zero;

            id = weaponObj.GetComponent<WeaponIdentification>();
            weapon = weaponData;

            // Set up firing points
            firePoint = id.FirePoint;

            Debug.Log("Enemy equipped weapon: " + weaponData.name);
        }

        public void UseWeapon()
        {
            if (canShoot && weapon != null)
            {
                performShootStyle?.Invoke(); // AI uses the same shooting method as the player
            }
        }

        public override void Aim()
        {
            // Override player-based aiming logic
            isAiming = true;
            if (weapon.applyBulletSpread) spread = weapon.aimSpreadAmount;

            // Adjust AI aiming from enemy's perspective instead of player camera
            if (enemyAimPoint)
            {
                id.aimPoint.position = enemyAimPoint.position;
                id.aimPoint.rotation = enemyAimPoint.rotation;
            }
        }

        public override void StopAim()
        {
            isAiming = false;
            spread = weapon.spreadAmount;
        }

        public void DropWeapon()
        {
            if (id == null) return;

            // Detach from AI and enable physics for pickup
            id.transform.SetParent(null);
            Rigidbody rb = id.gameObject.AddComponent<Rigidbody>();
            rb.isKinematic = false;
            rb.AddForce(Vector3.up * 2f, ForceMode.Impulse);

            // Enable Weapon Pickup script
            WeaponPickup pickup = id.gameObject.AddComponent<WeaponPickup>();
            pickup.enabled = true;

            Debug.Log("Enemy dropped weapon: " + id.gameObject.name);
        }

        public bool HasAmmo()
        {
            return id != null && id.bulletsLeftInMagazine > 0;
        }

        public void ReloadWeapon()
        {
            if (!Reloading) StartReload();
        }
    }
}
