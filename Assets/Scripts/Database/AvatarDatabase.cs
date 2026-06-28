using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "AvatarDatabase", menuName = "Sistema de Jogo/Avatar Database")]
public class AvatarDatabase : ScriptableObject
{
    public List<ItemLoja_AvatarData> todosOsAvatares;

    public Sprite EncontrarSpriteDoAvatarPeloID(int id)
    {
        if (todosOsAvatares == null)
        {
            return null;
        }

        foreach (ItemLoja_AvatarData avatar in todosOsAvatares)
        {
            if (avatar == null)
            {
                continue;
            }
            
            if (avatar.avatarID == id)
            {
                return avatar.iconeAvatar;
            }
        }

        return null;
    }
}