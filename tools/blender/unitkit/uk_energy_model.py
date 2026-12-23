import uk_dam_model
import uk_energy_parts
import uk_power_model


def build(model):
    builders = {
        "energy_coal": uk_power_model.coal,
        "energy_gas": uk_power_model.gas,
        "energy_geothermal": uk_power_model.geothermal,
        "energy_fusion": uk_power_model.fusion,
        "energy_dam": uk_dam_model.build,
        "energy_solar": uk_power_model.solar,
        "net_hvdc": uk_power_model.pylon,
    }
    if model.name == "energy_nuclear":
        from uk_sample_model import plant as nuclear

        nuclear(model)
    else:
        builders.get(model.name, uk_energy_parts.build)(model)
