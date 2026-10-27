// Add (hard code) an orbiting (point or directional) light to the scene. Light
// the scene using the Blinn-Phong Lighting Model.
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
// expects: PI, blinn_phong
void main()
{
  /////////////////////////////////////////////////////////////////////////////
  // Replace with your code 
  // colors for each object
  vec3 ka;
  vec3 kd;
  vec3 ks = vec3(1.0, 1.0, 1.0);
  float p = 500.0;
  if(is_moon) {
      ka = vec3(0.5, 0.5, 0.5);
      kd = vec3(0.5, 0.5, 0.5);
  }
  else {
      ka = vec3(0.2, 0.3, 0.8);
      kd = vec3(0.2, 0.3, 0.8);
  }

  // light that circles around once every 8 seconds
  float angle = 2.0 * M_PI * animation_seconds / 8.0;
  vec3 light_world = normalize(vec3(cos(angle), 1.0, sin(angle)));
  vec3 l = normalize((view * vec4(light_world, 0.0)).xyz);

  // surface direction and direction to the camera
  vec3 n = normalize(normal_fs_in);
  vec3 v = normalize(-view_pos_fs_in.xyz);

  color = blinn_phong(ka, kd, ks, p, n, v, l);
  /////////////////////////////////////////////////////////////////////////////
}
