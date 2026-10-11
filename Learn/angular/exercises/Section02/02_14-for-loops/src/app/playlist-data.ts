// The playlist's data. Don't change this file.

export interface Song {
  id: string;
  title: string;
  artist: string;
  duration: string;
}

export const PLAYLIST: Song[] = [
  { id: 's1', title: 'Open Road', artist: 'The Wanderers', duration: '3:42' },
  { id: 's2', title: 'Desert Lights', artist: 'Mira Sol', duration: '4:05' },
  { id: 's3', title: 'Coastline', artist: 'Blue Harbor', duration: '3:18' },
  { id: 's4', title: 'Midnight Diner', artist: 'Atlas Drums', duration: '2:57' },
  { id: 's5', title: 'Last Exit', artist: 'Nova Choir', duration: '5:11' },
];

export const UP_NEXT: Song[] = [
  { id: 's6', title: 'Sunrise Again', artist: 'Paper Lanterns', duration: '3:33' },
  { id: 's7', title: 'Highway Hum', artist: 'The Quiet Storm', duration: '4:20' },
  { id: 's8', title: 'Home at Last', artist: 'Mira Sol', duration: '3:01' },
];
