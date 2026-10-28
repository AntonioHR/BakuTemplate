using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(menuName = "BakuEngine/Tilemaps/PathRuleTile")]
public class PathRuleTile : RuleTile<RuleTile.TilingRuleOutput.Neighbor>
{

    public Sprite hideInGameplaySprite;


    public override bool RuleMatches(TilingRule rule, Vector3Int position, ITilemap tilemap, ref Matrix4x4 transform)
    {
        return base.RuleMatches(rule, position, tilemap, ref transform);
    }

    public override void GetTileData(
        Vector3Int position,
        ITilemap tilemap,
        ref TileData tileData)
    {
        base.GetTileData(position, tilemap, ref tileData);

        if(Application.isPlaying)
            tileData.sprite = tileData.sprite == hideInGameplaySprite ? null : tileData.sprite;
    }
}