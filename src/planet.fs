// Generate a procedural planet and orbiting moon. Use layers of (improved)
// Perlin noise to generate planetary features such as vegetation, gaseous
// clouds, mountains, valleys, ice caps, rivers, oceans. Don't forget about the
// moon. Use `animation_seconds` in your noise input to create (periodic)
// temporal effects.
//
// Uniforms:
uniform mat4 view;
uniform mat4 proj;
uniform float animation_seconds;
uniform bool is_moon;
// Inputs:
in vec3 sphere_fs_in;
in vec3 normal_fs_in;
in vec4 pos_fs_in; 
in vec4 view_pos_fs_in; 
// Outputs:
out vec3 color;
// expects: model, blinn_phong, bump_height, bump_position,
// improved_perlin_noise, tangent
void main()
{
  /////////////////////////////////////////////////////////////////////////////
  // Replace with your code 
  // Part 1: bumpy normal (same as bump.fs)
  vec3 s = normalize(sphere_fs_in);
  vec3 T;
  vec3 B;
  tangent(s, T, B);

  float step = 0.0001;
  vec3 p = bump_position(is_moon, s);
  vec3 p_T = bump_position(is_moon, s + step * T);
  vec3 p_B = bump_position(is_moon, s + step * B);

  vec3 bumpy_normal = normalize(cross(p_T - p, p_B - p));
  mat4 M = model(is_moon, animation_seconds);
  vec4 normal_direction = view * M * vec4(bumpy_normal, 0.0);
  vec3 n = normalize(normal_direction.xyz);

  // Part 2: the moon
  vec3 kd;
  vec3 ks = vec3(0.1, 0.1, 0.1);
  if(is_moon) {
      float moon_noise = improved_perlin_noise(2.0 * s);
      float shade = 0.6 + 0.6 * moon_noise;
      shade = clamp(shade, 0.3, 0.9);
      kd = vec3(shade, shade, shade);
  }
  else {
      // Part 3: the land, by height
      float height = bump_height(is_moon, s);

      kd = vec3(0.05, 0.2, 0.6);             // ocean
      ks = vec3(0.6, 0.6, 0.6);              // ocean is shiny
      if(height > 0.0) {
          kd = vec3(0.85, 0.8, 0.55);        // beach
          ks = vec3(0.1, 0.1, 0.1);
      }
      if(height > 0.004) {
          kd = vec3(0.15, 0.5, 0.15);        // grass
      }
      if(height > 0.014) {
          kd = vec3(0.45, 0.35, 0.25);       // mountain
      }
      if(height > 0.022) {
          kd = vec3(0.95, 0.95, 0.95);       // snowy peak
      }

      // ice caps at the top and bottom
      float wiggle = 0.1 * improved_perlin_noise(6.0 * s);
      float distance_from_middle = abs(s.y) + wiggle;
      if(distance_from_middle > 0.85) {
          kd = vec3(0.95, 0.95, 1.0);
      }

      // Part 4: moving clouds
      float t = animation_seconds;
      float drift_x = cos(0.2 * t);
      float drift_z = sin(0.2 * t);
      vec3 drift = vec3(drift_x, 0.0, drift_z);

      float cloud = improved_perlin_noise(3.0 * s + drift);
      float amount = (cloud - 0.1) * 4.0;
      amount = clamp(amount, 0.0, 1.0);

      vec3 white = vec3(1.0, 1.0, 1.0);
      kd = mix(kd, white, amount);
  }

  // Part 5: light it (same light as lit.fs)
  float angle = 2.0 * M_PI * animation_seconds / 8.0;
  vec3 light_world = normalize(vec3(cos(angle), 1.0, sin(angle)));
  vec4 light_direction = view * vec4(light_world, 0.0);
  vec3 l = normalize(light_direction.xyz);
  vec3 v = normalize(-view_pos_fs_in.xyz);

  color = blinn_phong(kd, kd, ks, 200.0, n, v, l);
  /////////////////////////////////////////////////////////////////////////////
}
