import uk_works_model


def build(model):
    {
        "ind_open_pit": uk_works_model.pit,
        "ind_factory": uk_works_model.factory,
        "ind_chip_fab": uk_works_model.chip,
        "ind_refinery": uk_works_model.refinery,
        "ind_steel_mill": uk_works_model.steel,
        "ind_mine_shaft": uk_works_model.shaft,
    }[model.name](model)
