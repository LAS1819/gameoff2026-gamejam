######################################
# SFX WORLD EVENTS
######################################

use_bpm 80

######################################
# PARAMETERS
######################################

set :world_amp, 1.25

######################################
# DEFINITIONS
######################################

### MEMORY_DISCOVERY ###
define :memory_discovery do |amp = get(:world_amp)|

  with_fx :reverb,
    room: 0.9,
    mix: 0.55 do

    use_synth :pretty_bell

    play :e5,
      amp: amp,
      attack: 0.03,
      sustain: 0.12,
      release: 0.30

    sleep 0.12

    play :g5,
      amp: amp * 0.8,
      release: 0.36

    sleep 0.16

    play :b5,
      amp: amp * 0.60,
      release: 0.50

  end

end

######################################

### SHELF_SECRET_ACTION ###
define :shelf_secret_action do |amp = get(:world_amp)|

  use_synth :pluck

  play :c3,
    amp: amp,
    release: 0.12

  sleep 0.09

  synth :noise,
    amp: amp * 0.45,
    attack: 0.02,
    sustain: 0.08,
    release: 0.20

  sleep 0.10

  use_synth :pluck

  play :g2,
    amp: amp * 0.55,
    release: 0.16

end

######################################

### PRESSURE_VALVE_ACTION ###
define :pressure_valve_action do |amp = get(:world_amp)|

  use_synth :pluck

  play :e3,
    amp: amp,
    attack: 0.01,
    sustain: 0.10,
    release: 0.18

  sleep 0.12

  with_fx :hpf,
    cutoff: 65 do

    synth :noise,
      amp: amp * 0.70,
      attack: 0.02,
      sustain: 0.30,
      release: 0.35

  end

  sleep 0.08

  use_synth :beep

  play :c4,
    amp: amp * 0.35,
    release: 0.10

end

######################################
### MONSTER_LOOP ###
define :monster_loop do |amp = get(:world_amp)|

  with_fx :reverb,
    room: 0.72,
    mix: 0.62 do

    with_fx :hpf,
      cutoff: 85 do

      with_fx :tremolo,
        phase: 0.18,
        depth: 0.42 do

        use_synth :saw

        play :g4,
          amp: amp * 0.62,
          attack: 0.32,
          sustain: 1.20,
          release: 0.68,
          cutoff: 72,
          res: 0.48

        sleep 0.50

        play :e4,
          amp: amp * 0.58,
          attack: 0.28,
          sustain: 1.20,
          release: 0.74,
          cutoff: 68,
          res: 0.52

        sleep 0.46

        use_synth :growl

        play :c4,
          amp: amp * 0.48,
          attack: 0.18,
          sustain: 0.82,
          release: 0.90,
          cutoff: 62,
          res: 0.58

      end

    end

  end

end

######################################

### ONIRIC_AMBULANCE_SIREN ###
define :oniric_ambulance_siren do |amp = get(:world_amp)|

  with_fx :reverb,
    room: 0.95,
    mix: 0.82 do

    with_fx :echo,
      phase: 0.58,
      decay: 5,
      mix: 0.34 do

      use_synth :sine

      play :a4,
        amp: amp * 0.34,
        attack: 0.75,
        sustain: 1.10,
        release: 1.20

      play :e5,
        amp: amp * 0.18,
        attack: 0.90,
        sustain: 0.90,
        release: 1.40

      sleep 1.25

      play :c5,
        amp: amp * 0.30,
        attack: 0.70,
        sustain: 1.20,
        release: 1.50

      play :g5,
        amp: amp * 0.16,
        attack: 1.00,
        sustain: 0.80,
        release: 1.60

      sleep 1.45

    end

  end

end

######################################
# LIVE LOOPS
######################################

live_loop :test_memory_discovery do
  stop

  memory_discovery

  sleep 4
end

######################################

live_loop :test_shelf_secret_action do
  stop

  shelf_secret_action

  sleep 4
end

######################################

live_loop :test_pressure_valve_action do
  stop

  pressure_valve_action

  sleep 4
end

######################################

live_loop :test_monster_loop do
  stop

  monster_loop

  sleep 2.2
end

######################################

live_loop :test_oniric_ambulance_siren do
  stop

  oniric_ambulance_siren

  sleep 8
end

######################################
# SFX TEST ALL
live_loop :test_all_world_event_sfx do
  memory_discovery
  sleep 8
  shelf_secret_action
  sleep 8
  pressure_valve_action
  sleep 8
  monster_loop
  sleep 8
  oniric_ambulance_siren
  sleep 8
end
