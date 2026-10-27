// Given a 3d position as a seed, compute an even smoother procedural noise
// value. "Improving Noise" [Perlin 2002].
//
// Inputs:
//   st  3D seed
// Values between  -½ and ½ ?
//
// expects: random_direction, improved_smooth_step
float improved_perlin_noise( vec3 st) 
{
  /////////////////////////////////////////////////////////////////////////////
  // Replace with your code 

  // Part 1: find the cube we are in
  vec3 cell = floor(st);
  vec3 f = st - cell;

  // Part 2: one value from each of the 8 corners
  vec3 c000 = cell + vec3(0.0, 0.0, 0.0);
  vec3 c100 = cell + vec3(1.0, 0.0, 0.0);
  vec3 c010 = cell + vec3(0.0, 1.0, 0.0);
  vec3 c110 = cell + vec3(1.0, 1.0, 0.0);
  vec3 c001 = cell + vec3(0.0, 0.0, 1.0);
  vec3 c101 = cell + vec3(1.0, 0.0, 1.0);
  vec3 c011 = cell + vec3(0.0, 1.0, 1.0);
  vec3 c111 = cell + vec3(1.0, 1.0, 1.0);

  float n000 = dot(random_direction(c000), st - c000);
  float n100 = dot(random_direction(c100), st - c100);
  float n010 = dot(random_direction(c010), st - c010);
  float n110 = dot(random_direction(c110), st - c110);
  float n001 = dot(random_direction(c001), st - c001);
  float n101 = dot(random_direction(c101), st - c101);
  float n011 = dot(random_direction(c011), st - c011);
  float n111 = dot(random_direction(c111), st - c111);

  // Part 3: blend the 8 values smoothly (the only change!)
  vec3 s = improved_smooth_step(f);

  float n00 = mix(n000, n100, s.x);
  float n10 = mix(n010, n110, s.x);
  float n01 = mix(n001, n101, s.x);
  float n11 = mix(n011, n111, s.x);

  float n0 = mix(n00, n10, s.y);
  float n1 = mix(n01, n11, s.y);

  return mix(n0, n1, s.z);
  /////////////////////////////////////////////////////////////////////////////
}

