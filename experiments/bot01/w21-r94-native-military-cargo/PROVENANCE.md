# Native military-cargo provenance — Huamei B, f65

Read-only Astra 6.2 source audit; no new game. Current first St. George delivery actually used armor #93 ×5, guns #90 ×5, cannon #91 ×2, not ship-mounted cannon equipment. Goal was to find a new source before the normal London leg.

- Scanned all seven pinned `data/event_all_scripts_*.json` for `change_world` class7/sub0 (word>>24 equals 0x70, commodity byte and signed delta), the path dispatched through `EventWorldEffects.cs:294–302` into the fleet cargo writer in `EventWorldEffects.More.cs:81–124`. None adds #90/#91/#93. Huamei E291/E292/E293 delete 5/5/2. The only positive cargo opcode in all scripts adds two #94 for hero1 E44, irrelevant to this route.
- Pier/Plaza cargo writer takes existing manifest rows; shipyard takes existing sold-hull cargo and newly bought hulls clear slots. Cannon equipment writes Ship.CannonId, not a #91 crate. Supply villages and FillSupplies affect water/food only. TradeCartRules is the already-known market channel.
- Nonempty NPC boarding transfers an existing single NPC commodity, limited by actual captured cargo rooms; it is not a new source independent of the origin market. No verified early full 5/5/2 manifest. The separate empty-pirate hypothesis already audited was not rerun.
- An alternate early load would still need an actual normal first T29 delivery and retain 12 crates through mandatory visits. R94's London routine sells all earlier cargo before the proven load.

Bottom line: no verified quest/supply/order source outside known markets and loot. Do not build or time a route based on nonexistent rewards.
