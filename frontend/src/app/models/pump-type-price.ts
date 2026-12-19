export interface PumpTypeRates {
    /** GEL per dismantle/assembly (stationary pumps). Null when not set. */
    dismantleAssemblePrice: number | null
    /** GEL per additional standing (relocation). */
    additionalStandingPrice: number | null
    /** GEL for an idle operation. */
    idlePrice: number | null
}

/** Rates for stationary or non-stationary pumps (the plate's "სტაციონარი" flag). */
export interface PumpTypePrice extends PumpTypeRates {
    /** Only stationary pumps have dismantle/assembly. */
    isStationary: boolean
    /** Plate numbers the rates apply to. */
    plates: string[]
}

export interface PumpTypePriceUpdateResult {
    price: PumpTypePrice
    /** Reports whose price was recalculated. */
    repricedReports: number
}
