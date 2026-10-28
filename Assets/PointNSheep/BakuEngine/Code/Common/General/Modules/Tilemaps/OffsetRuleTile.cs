using System;
using System.Collections;
using System.Collections.Generic;
using TriInspector;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(menuName = "BakuEngine/Tilemaps/OffsetRuleTile")]
public class OffsetRuleTile : RuleTile<RuleTile.TilingRule.Neighbor> {

    [Serializable]
    public class OffsetPreset
    {
        public float zOffset;
        public List<Sprite> sprites;
    }

    public List<TileBase> siblingTiles;
    public List<OffsetPreset> presets;
    public OffsetPreset defaultPreset;

    public override bool RuleMatch(int neighbor, TileBase other)
    {
        
        if (other is RuleOverrideTile ot)
            other = ot.m_InstanceTile;
        
        if(siblingTiles.Contains(other))
            other = this;

        switch (neighbor)
        {
            case TilingRuleOutput.Neighbor.This: return other == this;
            case TilingRuleOutput.Neighbor.NotThis: return other != this;
        }

        return true;
    }
    
    public override void GetTileData(
        Vector3Int position,
        ITilemap tilemap,
        ref TileData tileData)
    {
        base.GetTileData(position, tilemap, ref tileData);

        OffsetPreset p = GetOffsetFor(ref tileData);
        
        tileData.transform *= Matrix4x4.Translate(p.zOffset * Vector3.forward);
    }

    private OffsetPreset GetOffsetFor(ref TileData tileData)
    {
        var spr = tileData.sprite;
        return presets.Find(p => p.sprites.Contains(spr)) ?? defaultPreset;
    }
}