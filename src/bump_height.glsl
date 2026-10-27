// Create a bumpy surface by using procedural noise to generate a height (
// displacement in normal direction).
//
// Inputs:
//   is_moon  whether we're looking at the moon or centre planet
//   s  3D position of seed for noise generation
// Returns elevation adjust along normal (values between -0.1 and 0.1 are
//   reasonable.
float bump_height( bool is_moon, vec3 s)
{
  /////////////////////////////////////////////////////////////////////////////
  // Replace with your code 
  float big = improved_perlin_noise(4.0 * s);
  float small = improved_perlin_noise(12.0 * s);

  if(is_moon) {
      return 0.08 * big + 0.04 * small;
  }

  float height = 0.05 * big + 0.02 * small;
  if(height < 0.0) {
      height = 0.0;
  }
  return height;
  /////////////////////////////////////////////////////////////////////////////
}
