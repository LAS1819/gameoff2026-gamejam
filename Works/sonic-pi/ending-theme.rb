## ENDING ##

use_bpm 60

set :active_channels, [:channel_1]
set :arrangement_step, 0

## Channel Sequence
define :arrangement do
  sleep 8
  set :active_channels, [:channel_1, :channel_2]
  sleep 16
  set :active_channels, [:channel_1, :channel_2, :channel_3]
  sleep 16
  set :active_channels, [:channel_1, :channel_2, :channel_3, :channel_4]
  sleep 32
  set :active_channels, [:channel_1, :channel_4]
  sleep 16
  set :active_channels, [:channel_1, :channel_2, :channel_3, :channel_4]
  sleep 32
  set :active_channels, [:channel_1, :channel_2, :channel_3]
  sleep 16
  set :active_channels, [:channel_1, :channel_2]
  sleep 16
  set :active_channels, [:channel_2]
  puts "Arrangement END"
end

### MAIN PIANO ###
define :main_piano_base do
  use_synth :piano
  
  play_chord [:e3,:g3,:b3], sustain: 0.2, release: 1.8, amp: 0.9
  sleep 1
  
  play_chord [:e3,:g3,:b3], sustain: 0.2, release: 1.2, amp: 0.7
  sleep 1
  
  play_chord [:d3,:f3,:a3], sustain: 0.2, release: 1.6, amp: 0.9
  sleep 1
  
  play_chord [:d3,:f3,:a3], sustain: 0.2, release: 1.0, amp: 0.7
  sleep 1
  
end

## MAIN PIANO MELODY
define :main_piano_melody do
  
  use_synth :piano
  
  play :b4, amp: 0.6, release: 0.8
  sleep 1
  
  play :a4, amp: 0.5, release: 0.8
  sleep 1
  
  play :g4, amp: 0.6, release: 1.2
  sleep 2
end

## VARIACIÓN A: original, solo con color melancólico
define :melody_a do
  use_synth :piano
  play :b4, amp: 0.7, release: 1.5, detune: 0.05
  sleep 1
  play :a4, amp: 0.5, release: 1.5, detune: -0.04
  sleep 1
  play :g4, amp: 0.55, release: 2.5, detune: 0.04
  sleep 2
end

## VARIACIÓN B: motivo original + cola que se queda en tensión suave
## (b-a-g → desciende a f# y se queda ahí, sin resolver a e)
define :melody_b do
  use_synth :piano
  play :b4, amp: 0.55, release: 1.2
  sleep 1
  play :a4, amp: 0.5, release: 1.2
  sleep 1
  play :g4, amp: 0.5, release: 1.2
  sleep 0.5
  play :f#4, amp: 0.45, release: 1.5
  sleep 0.5
  play :a4, amp: 0.45, release: 2.5, detune: 0.06   # vuelve arriba: deja "abierto"
  sleep 2
end

## VARIACIÓN C: frase ascendente melancólica (arco claro)
## sube por el acorde de Em y se queda en la novena (f#) sobre D
define :melody_c do
  use_synth :piano
  play :e4, amp: 0.45, release: 1.0
  sleep 1
  play :g4, amp: 0.5, release: 1.0
  sleep 1
  play :b4, amp: 0.55, release: 1.5
  sleep 1
  play :a4, amp: 0.5, release: 2.5, detune: 0.05
  sleep 2
end

## VARIACIÓN D: la misma célula b-a-g pero una octava abajo (más íntima)
define :melody_d do
  use_synth :piano
  play :b3, amp: 0.5, release: 1.5
  sleep 1
  play :a3, amp: 0.45, release: 1.5
  sleep 1
  play :g3, amp: 0.5, release: 2.5, detune: 0.05
  sleep 1
  play :e3, amp: 0.4, release: 3.0                  # baja al registro grave: cierre
  sleep 2
end

## VARIACIÓN E: frase larga tipo "tema" (4 compases de respiro)
define :melody_e do
  use_synth :piano
  play :g4, amp: 0.5, release: 1.2
  sleep 1
  play :a4, amp: 0.5, release: 1.2
  sleep 1
  play :b4, amp: 0.55, release: 1.8
  sleep 1.5
  play :a4, amp: 0.5, release: 1.5
  sleep 1
  play :g4, amp: 0.5, release: 1.5
  sleep 0.5
  play :f#4, amp: 0.45, release: 3.0, detune: 0.06  # cae y se queda: melancolía pura
  sleep 2
end

## VARIACIÓN F: motivo original + capa hollow tenue (color, no disonancia)
define :melody_f do
  use_synth :piano
  play :b4, amp: 0.6, release: 1.5
  in_thread do
    use_synth :hollow
    play :b3, amp: 0.2, release: 4.0, detune: 0.1
  end
  sleep 1
  play :a4, amp: 0.5, release: 1.5
  sleep 1
  play :g4, amp: 0.55, release: 3.0, detune: 0.05
  sleep 2
end


## TRIP HOP SNARE
define :triphop_snare do
  sample :elec_snare, amp: 0.8
end

## TRIP HOP KICK
define :triphop_kick do
  sample :bd_haus, amp: 1.2, rate: 0.7
end


##############################################
set :melody_pattern, [
  :melody_a,   # tema principal (ancla)
  :melody_c,   # respuesta ascendente
  :melody_b,   # variación del tema que deja abierto
  :melody_e,   # frase larga, respiro
  :melody_a,   # vuelve al tema: reconocimiento
  :melody_d,   # íntima, registro grave
  :melody_f    # tema con capa ambient
]
set :melody_index, 0

with_fx :reverb, room: 0.85, mix: 0.5 do
  ## CHANEL 1 ##
  live_loop :channel_1 do
    if get[:active_channels].include?(:channel_1)
      main_piano_base
    else
      sleep 4
    end
  end
  
  
  ## CHANEL 2 ##
  live_loop :channel_2 do
    #stop
    if get[:active_channels].include?(:channel_2)
      sleep 1
      triphop_snare
      sleep 3
    else
      sleep 4
    end
  end
  
  ## CHANEL 3 ##
  live_loop :channel_3 do
    if get[:active_channels].include?(:channel_3)
      triphop_kick
      sleep 2
      triphop_kick
      sleep 2
    else
      sleep 4
    end
  end
  
  ## CHANEL 4 ##
  ##| live_loop :channel_4 do
  ##|   stop
  ##|   sleep 4
  ##|   main_piano_melody
  ##| end
  
  ## CHANNEL 4 con patrón más oscuro y pausas largas
  live_loop :channel_4 do
    if get[:active_channels].include?(:channel_4)
      pat = get[:melody_pattern]
      idx = get[:melody_index]
      send(pat[idx % pat.length])
      set :melody_index, idx + 1
      sleep 4
    else
      sleep 4
    end
    
    ## Reverb global (descomenta al final)
    # with_fx :reverb, room: 0.9, mix: 0.6 do
    #   live_loop :channel_4 do ... end
    # end
  end
  
  live_loop :arrangement_control do
    #stop
    arrangement
    stop
  end
  
end