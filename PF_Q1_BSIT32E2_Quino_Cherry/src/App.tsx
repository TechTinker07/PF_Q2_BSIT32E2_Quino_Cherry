import { useState } from 'react';
import PokemonCard from './components/PokemonCard';
import PokemonSelector from './components/PokemonSelector';
import type { Pokemon } from './types';

export default function App() {
  const [pokemon, setPokemon] = useState<Pokemon | null>(null);

  function handleSelect(name: string) {
  fetch(`http://localhost:5027/api/pokemon/name/${name}`)
    .then(res => {
      if (!res.ok) throw new Error('Pokemon not found');
      return res.json();
    })
    .then(data => {
      const clean: Pokemon = {
        id: data.id,
        name: data.name,
        height: data.height,
        weight: data.weight,
        imageUrl: data.sprite
      };
      setPokemon(clean);
    })
    .catch(err => console.error('Fetch error:', err));
}
  return (
    <div style={{ display: 'flex', flexDirection: 'column', alignItems: 'center', marginTop: '50px' }}>
      <h1>Pokémon Explorer</h1>
      <PokemonSelector onSelect={handleSelect} />
      {pokemon && <PokemonCard pokemon={pokemon} />}
    </div>
  );
}