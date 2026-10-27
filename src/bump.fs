// Set the pixel color using Blinn-Phong shading (e.g., with constant blue and
// gray material color) with a bumpy texture.
// 
// Uniforms:
uniform mat4 view;
uniform mat4 proj;
uniform float animation_seconds;
uniform bool is_moon;
// Inputs:
//                     linearly interpolated from tessellation evaluation shader
//                     output
in vec3 sphere_fs_in;
in vec3 normal_fs_in;
in vec4 pos_fs_in; 
in vec4 view_pos_fs_in; 
// Outputs:
//               rgb color of this pixel
out vec3 color;
// expects: model, blinn_phong, bump_height, bump_position,
// improved_perlin_noise, tangent
void main()
{
  /////////////////////////////////////////////////////////////////////////////
  // Replace with your code 
  // Part 1: the spot on the ball, and two flat directions
  vec3 s = normalize(sphere_fs_in);
  vec3 T;
  vec3 B;
  tangent(s, T, B);

  // Part 2: the bumpy point, and two points a tiny step away
  float step = 0.0001;
  vec3 p = bump_position(is_moon, s);
  vec3 p_T = bump_position(is_moon, s + step * T);
  vec3 p_B = bump_position(is_moon, s + step * B);

  // Part 3: the new (bumpy) normal
  vec3 bumpy_normal = normalize(cross(p_T - p, p_B - p));
  mat4 M = model(is_moon, animation_seconds);
  vec3 n = normalize((view * M * vec4(bumpy_normal, 0.0)).xyz);

  // Part 4: color and light (same light as lit.fs)
  vec3 kd;
  if(is_moon) {
      kd = vec3(0.5, 0.5, 0.5);
  }
  else {
      kd = vec3(0.1, 0.3, 0.8);
      if(bump_height(is_moon, s) > 0.0) {
          kd = vec3(0.2, 0.6, 0.2);
      }
  }
  vec3 ks = vec3(0.3, 0.3, 0.3);

  float angle = 2.0 * M_PI * animation_seconds / 8.0;
  vec3 light_world = normalize(vec3(cos(angle), 1.0, sin(angle)));
  vec3 l = normalize((view * vec4(light_world, 0.0)).xyz);
  vec3 v = normalize(-view_pos_fs_in.xyz);

  color = blinn_phong(kd, kd, ks, 200.0, n, v, l);
  /////////////////////////////////////////////////////////////////////////////
}
